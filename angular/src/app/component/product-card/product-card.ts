import { ToasterService } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, input } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '@abp/ng.core';
import { CartService } from 'src/app/proxy/carts';
import { ProductDto } from 'src/app/proxy/products/models';
import { CartStateService } from 'src/app/shared/services/cart-state.service';

@Component({
  selector: 'app-product-card',
  imports: [CommonModule, RouterModule],
  templateUrl: './product-card.html',
  styleUrl: './product-card.scss',
})
export class ProductCard {
  product = input.required<ProductDto>();
  private readonly authService = inject(AuthService);
  private readonly cartService = inject(CartService);
  private readonly toaster = inject(ToasterService);
  private readonly router = inject(Router);
  private readonly cartState = inject(CartStateService);

  onAddToCart(event: Event) {
    // 1. Ngăn chặn sự kiện nổi bọt (không nhảy sang trang chi tiết sản phẩm)
    event.stopPropagation();
    event.preventDefault();

    // 2. Gọi API thêm vào giỏ hàng
    const input = {
      productId: this.product().id,
      quantity: 1, // Mặc định mỗi lần bấm là thêm 1 sản phẩm
    };

    this.cartService.addToCart(input).subscribe({
      next: () => {
        // Hiển thị thông báo thành công
        this.toaster.success('Đã thêm ' + this.product().name + ' vào giỏ hàng!', 'Thành công');
        // Cập nhật số lượng giỏ hàng trên navbar
        this.cartState.loadCartCount();
      },
      error: err => {
        // Nếu 401 (không đăng nhập), yêu cầu đăng nhập
        if (err.status === 401) {
          this.toaster.warn('Vui lòng đăng nhập để thêm vào giỏ hàng');
          this.authService.navigateToLogin({ prompt: 'login' });
        } else {
          // Xử lý lỗi khác (ví dụ: hết hàng)
          this.toaster.error('Lỗi khi thêm vào giỏ hàng');
          console.error('Lỗi thêm giỏ hàng:', err);
        }
      },
    });
  }

  // Mua ngay: Thêm vào giỏ rồi chuyển hướng thẳng đến trang giỏ hàng
  onBuyNow(event: Event) {
    event.stopPropagation();
    this.cartService.addToCart({ productId: this.product().id, quantity: 1 }).subscribe({
      next: () => {
        this.cartState.loadCartCount();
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
