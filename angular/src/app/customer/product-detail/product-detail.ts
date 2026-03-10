import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService, ConfigStateService } from '@abp/ng.core';
import { ProductDto } from 'src/app/proxy/products/models';
import { ProductService } from 'src/app/proxy/products/product.service';
import { Navbar } from 'src/app/component/navbar/navbar';
import { Footer } from 'src/app/component/footer/footer';
import { FormsModule } from '@angular/forms';
import { CartService } from 'src/app/proxy/carts/cart.service';
import { ToasterService } from '@abp/ng.theme.shared';
import { CartStateService } from 'src/app/shared/services/cart-state.service';
import { ReviewService } from 'src/app/proxy/reviews/review.service';
import type { ReviewDto } from 'src/app/proxy/reviews/models';

@Component({
  selector: 'app-product-detail',
  imports: [CommonModule, Navbar, Footer, FormsModule],
  templateUrl: './product-detail.html',
  styleUrl: './product-detail.scss',
})
export class ProductDetail implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private authService = inject(AuthService);
  private configState = inject(ConfigStateService);
  private productService = inject(ProductService);
  private cartService = inject(CartService);
  private reviewService = inject(ReviewService);
  private toaster = inject(ToasterService);
  private cartState = inject(CartStateService);

  product = signal<ProductDto | null>(null);
  quantity = signal<number>(1);
  reviews = signal<ReviewDto[]>([]);
  reviewRating = signal<number>(0);
  reviewComment = signal<string>('');
  reviewSubmitting = signal<boolean>(false);
  showReviewForm = signal<boolean>(false);
  canReview = signal<boolean>(false);
  canReviewLoading = signal<boolean>(false);
  editingReviewId = signal<string | null>(null);

  currentUserId = computed(() => this.configState.getDeep('currentUser.id'));
  isAuthenticated = computed(() => this.authService.isAuthenticated);
  alreadyReviewed = computed(() => {
    const uid = this.currentUserId();
    if (!uid) return false;
    return this.reviews().some(r => r.userId === uid);
  });

  ngOnInit() {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.productService.get(id).subscribe(res => {
        this.product.set(res);
        this.loadReviews(id);
        if (this.authService.isAuthenticated) {
          this.loadCanReview(id);
        }
      });
    }
  }

  loadCanReview(productId: string) {
    this.canReviewLoading.set(true);
    this.reviewService.getCanReview(productId).subscribe({
      next: v => {
        this.canReview.set(v === true);
        this.canReviewLoading.set(false);
      },
      error: () => {
        this.canReview.set(false);
        this.canReviewLoading.set(false);
      },
    });
  }

  loadReviews(productId: string) {
    this.reviewService.getListByProduct(productId).subscribe(list => {
      this.reviews.set(list ?? []);
      if (this.authService.isAuthenticated) {
        this.loadCanReview(productId);
      }
    });
  }

  setReviewRating(r: number) {
    this.reviewRating.set(r);
  }

  submitReview() {
    const p = this.product();
    if (!p?.id) return;
    const rating = this.reviewRating();
    if (rating < 1 || rating > 5) {
      this.toaster.warn('Vui lòng chọn từ 1 đến 5 sao');
      return;
    }
    this.reviewSubmitting.set(true);
    this.reviewService
      .create({
        productId: p.id,
        rating,
        comment: this.reviewComment()?.trim() || '',
      })
      .subscribe({
        next: () => {
          this.reviewSubmitting.set(false);
          this.reviewRating.set(0);
          this.reviewComment.set('');
          this.showReviewForm.set(false);
          this.loadReviews(p.id!);
          this.toaster.success('Cảm ơn bạn đã đánh giá sản phẩm!');
        },
        error: err => {
          this.reviewSubmitting.set(false);
          const msg = err?.error?.error?.message;
          if (
            msg?.includes('ReviewBeforePurchaseNotAllowed') ||
            msg?.includes('LaptopPC:ReviewBeforePurchaseNotAllowed')
          ) {
            this.toaster.warn('Bạn cần mua và nhận hàng thành công trước khi đánh giá');
          } else if (
            msg?.includes('AlreadyReviewed') ||
            msg?.includes('LaptopPC:AlreadyReviewed')
          ) {
            this.toaster.warn('Bạn đã đánh giá sản phẩm này rồi');
          } else if (msg?.includes('InvalidRating') || msg?.includes('LaptopPC:InvalidRating')) {
            this.toaster.warn('Đánh giá phải từ 1 đến 5 sao');
          } else {
            this.toaster.error('Không thể gửi đánh giá. Vui lòng thử lại sau.');
          }
        },
      });
  }

  openReviewForm() {
    if (!this.authService.isAuthenticated) {
      this.toaster.warn('Vui lòng đăng nhập để đánh giá sản phẩm');
      this.authService.navigateToLogin({ prompt: 'login' });
      return;
    }
    this.editingReviewId.set(null);
    this.showReviewForm.set(true);
  }

  canEditReview(r: ReviewDto): boolean {
    const uid = this.currentUserId();
    if (!uid || r.userId !== uid) return false;
    return (r.editCount ?? 0) < 1;
  }

  startEditReview(r: ReviewDto) {
    this.reviewRating.set(r.rating ?? 0);
    this.reviewComment.set(r.comment ?? '');
    this.editingReviewId.set(r.id ?? null);
    this.showReviewForm.set(false);
  }

  cancelEditReview() {
    this.editingReviewId.set(null);
  }

  submitEditReview() {
    const reviewId = this.editingReviewId();
    const p = this.product();
    if (!reviewId || !p?.id) return;
    const rating = this.reviewRating();
    if (rating < 1 || rating > 5) {
      this.toaster.warn('Vui lòng chọn từ 1 đến 5 sao');
      return;
    }
    this.reviewSubmitting.set(true);
    this.reviewService
      .update({
        id: reviewId,
        rating,
        comment: this.reviewComment()?.trim() ?? '',
      })
      .subscribe({
        next: () => {
          this.reviewSubmitting.set(false);
          this.editingReviewId.set(null);
          this.reviewRating.set(0);
          this.reviewComment.set('');
          this.loadReviews(p.id!);
          this.toaster.success('Đã cập nhật đánh giá!');
        },
        error: err => {
          this.reviewSubmitting.set(false);
          const msg = err?.error?.error?.message ?? '';
          if (msg.includes('ReviewAlreadyEdited')) {
            this.toaster.warn('Bạn chỉ có thể chỉnh sửa đánh giá 1 lần');
          } else {
            this.toaster.error('Không thể cập nhật đánh giá.');
          }
        },
      });
  }

  // Hàm tăng số lượng
  increase() {
    if (this.quantity() < (this.product()?.stock || 0)) {
      this.quantity.update(q => q + 1);
    }
  }

  // Hàm giảm số lượng
  decrease() {
    if (this.quantity() > 1) {
      this.quantity.update(q => q - 1);
    }
  }

  // Hàm xử lý khi người dùng nhập tay vào ô input
  onQuantityChange(value: number) {
    const stock = this.product()?.stock || 0;
    if (value > stock) {
      this.quantity.set(stock);
      this.toaster.warn(`Chỉ còn ${stock} sản phẩm trong kho`);
    } else if (value < 1) {
      this.quantity.set(1);
    } else {
      this.quantity.set(value);
    }
  }

  onAddToCart() {
    this.cartService
      .addToCart({
        productId: this.product().id,
        quantity: this.quantity(),
      })
      .subscribe({
        next: () => {
          this.toaster.success('Đã thêm vào giỏ hàng');
          this.cartState.loadCartCount();
        },
        error: err => {
          // Nếu 401 (không đăng nhập), yêu cầu đăng nhập
          if (err.status === 401) {
            this.toaster.warn('Vui lòng đăng nhập để thêm vào giỏ hàng');
            this.authService.navigateToLogin({ prompt: 'login' });
          } else {
            this.toaster.error('Lỗi khi thêm vào giỏ hàng');
            console.error('AddToCart error:', err);
          }
        },
      });
  }

  onBuyNow() {
    this.cartService
      .addToCart({
        productId: this.product().id,
        quantity: this.quantity(),
      })
      .subscribe({
        next: () => {
          this.router.navigate(['/cart']);
        },
        error: err => {
          // Nếu 401 (không đăng nhập), yêu cầu đăng nhập
          if (err.status === 401) {
            this.toaster.warn('Vui lòng đăng nhập để mua hàng');
            this.authService.navigateToLogin({ prompt: 'login' });
          } else {
            this.toaster.error('Lỗi khi thêm vào giỏ hàng');
            console.error('BuyNow error:', err);
          }
        },
      });
  }
}
