import { AuthService, ConfigStateService } from '@abp/ng.core';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { CategoryDto, CategoryService } from 'src/app/proxy/categories';
import { CartStateService } from 'src/app/shared/services/cart-state.service';

@Component({
  selector: 'app-navbar',
  imports: [CommonModule, RouterModule],
  templateUrl: './navbar.html',
  styleUrl: './navbar.scss',
})
export class Navbar implements OnInit {
  // Inject các services cần thiết
  public readonly authService = inject(AuthService);
  public readonly configState = inject(ConfigStateService);
  private readonly categoryService = inject(CategoryService);
  private readonly router = inject(Router);
  private readonly cartState = inject(CartStateService);

  // Signal lưu trữ danh sách danh mục cho menu
  categories = signal<CategoryDto[]>([]);

  get cartCount() {
    return this.cartState.cartCount;
  }

  ngOnInit() {
    // Tự động tải danh sách danh mục khi navbar khởi tạo
    this.loadCategories();
    // Chỉ ra lệnh load giỏ hàng nếu đã có tài khoản
    if (this.authService.isAuthenticated) {
      this.cartState.loadCartCount();
    }
  }

  loadCategories() {
    this.categoryService.getList({ maxResultCount: 20 } as any).subscribe({
      next: res => {
        this.categories.set(res.items || []);
      },
      error: err => console.error('Lỗi khi tải danh mục:', err),
    });
  }

  // Hàm xử lý tìm kiếm (Dùng cho ô input trong HTML)
  onSearch(keyword: string) {
    const trimmedKeyword = keyword?.trim();
    if (!trimmedKeyword) {
      this.router.navigate(['/products']);
      return;
    }
    // Chuyển hướng đến trang sản phẩm kèm tham số lọc
    this.router.navigate(['/products'], { queryParams: { filter: trimmedKeyword } });
  }

  // Kiểm tra trạng thái đăng nhập
  get hasLoggedIn(): boolean {
    return this.authService.isAuthenticated;
  }

  login() {
    // Force identity provider to show login prompt to avoid silent SSO
    this.authService.navigateToLogin({ prompt: 'login' });
  }

  logout() {
    this.authService.logout().subscribe({
      next: () => {
        // Sau khi logout thành công, điều hướng về trang chủ
        this.router.navigate(['/']);
      },
      error: err => console.error('Logout error:', err),
    });
  }
}
