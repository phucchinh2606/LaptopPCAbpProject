import { Component, inject, OnDestroy, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ProductDto, ProductService } from 'src/app/proxy/products';
import { Footer } from 'src/app/component/footer/footer';
import { Navbar } from 'src/app/component/navbar/navbar';
import { CategoryDto, CategoryService } from 'src/app/proxy/categories';
import { Subject } from 'rxjs/internal/Subject';
import { debounceTime, distinctUntilChanged, takeUntil } from 'rxjs';
import { ProductCard } from 'src/app/component/product-card/product-card';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-product-page',
  imports: [Footer, Navbar, CommonModule, FormsModule, RouterModule, ProductCard],
  templateUrl: './product-page.html',
  styleUrl: './product-page.scss',
})
export class ProductPage implements OnInit, OnDestroy {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly destroy$ = new Subject<void>();
  private readonly searchSubject = new Subject<string>();

  // Data signals
  products = signal<ProductDto[]>([]);
  categories = signal<CategoryDto[]>([]);

  // Filter states
  filter = '';
  selectedCategoryId: string | null = null;
  minPrice: number | null = null;
  maxPrice: number | null = null;

  ngOnInit() {
    // 1. Lấy danh sách category cho bộ lọc (giữ nguyên)
    this.categoryService.getList({ maxResultCount: 100 } as any).subscribe(res => {
      this.categories.set(res.items);
    });

    // 2. QUAN TRỌNG: Lắng nghe queryParams để lấy từ khóa 'filter' từ Navbar
    this.route.queryParams.pipe(takeUntil(this.destroy$)).subscribe(params => {
      // Cập nhật giá trị filter từ URL vào biến filter của component
      this.filter = params['filter'] || '';

      // Nếu có categoryId trên URL thì cũng cập nhật luôn
      this.selectedCategoryId = params['categoryId'] || null;

      // Gọi hàm load dữ liệu
      this.loadProducts();
    });

    // 3. Xử lý tìm kiếm tại chỗ (debounce) khi người dùng gõ trực tiếp ở trang Product
    this.searchSubject
      .pipe(debounceTime(500), distinctUntilChanged(), takeUntil(this.destroy$))
      .subscribe(val => {
        // Thay vì chỉ loadProducts, ta cập nhật URL để đồng bộ
        this.router.navigate([], {
          relativeTo: this.route,
          queryParams: { filter: val },
          queryParamsHandling: 'merge', // Giữ lại các params khác như categoryId
        });
      });
  }

  loadProducts() {
    this.productService
      .getList({
        filter: this.filter,
        categoryId: this.selectedCategoryId,
        minPrice: this.minPrice,
        maxPrice: this.maxPrice,
        maxResultCount: 20,
      } as any)
      .subscribe(res => {
        this.products.set(res.items);
      });
  }

  onSearchChange(event: any) {
    this.searchSubject.next(event.target.value);
  }

  resetFilters() {
    this.filter = '';
    this.selectedCategoryId = null;
    this.minPrice = null;
    this.maxPrice = null;
    this.loadProducts();
  }

  ngOnDestroy() {
    this.destroy$.next();
    this.destroy$.complete();
  }
}
