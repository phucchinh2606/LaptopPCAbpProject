import { inject, Injectable, signal } from '@angular/core';
import { AuthService } from '@abp/ng.core';
import { CartService } from 'src/app/proxy/carts/cart.service';

@Injectable({ providedIn: 'root' })
export class CartStateService {
  private readonly cartService = inject(CartService);
  private readonly authService = inject(AuthService);

  // Signal lưu trữ số lượng sản phẩm
  cartCount = signal<number>(0);

  loadCartCount() {
    // KIỂM TRA: Nếu chưa đăng nhập thì dừng lại luôn, không gọi API
    if (!this.authService.isAuthenticated) {
      this.cartCount.set(0);
      return;
    }

    this.cartService.getCart().subscribe({
      next: cart => {
        const count = cart.items?.reduce((acc, item) => acc + item.quantity, 0) || 0;
        this.cartCount.set(count);
      },
      error: err => {
        // Nếu lỡ có lỗi 401 ở đây, ta reset count về 0 thay vì để mặc định
        this.cartCount.set(0);
      },
    });
  }
}
