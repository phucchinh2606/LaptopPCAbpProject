import { ToasterService } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterModule } from '@angular/router';
import { Footer } from 'src/app/component/footer/footer';
import { Navbar } from 'src/app/component/navbar/navbar';
import { CartDto, CartService } from 'src/app/proxy/carts';
import { ProductService } from 'src/app/proxy/products/product.service';
import { CartStateService } from 'src/app/shared/services/cart-state.service';

@Component({
  selector: 'app-cart-page',
  imports: [Footer, Navbar, CommonModule, RouterModule],
  templateUrl: './cart-page.html',
  styleUrl: './cart-page.scss',
})
export class CartPage implements OnInit {
  private readonly cartService = inject(CartService);
  private readonly toaster = inject(ToasterService);
  private readonly cartState = inject(CartStateService);

  cart = signal<CartDto>({ items: [], totalAmount: 0 });
  selectedProductIds = signal<Set<string>>(new Set());

  ngOnInit() {
    this.loadCart();
  }

  loadCart() {
    this.cartService.getCart().subscribe(res => {
      this.cart.set(res);
    });
  }

  toggleSelectItem(productId: string) {
    const selected = new Set(this.selectedProductIds());
    if (selected.has(productId)) {
      selected.delete(productId);
    } else {
      selected.add(productId);
    }
    this.selectedProductIds.set(selected);
  }

  toggleSelectAll() {
    const allIds = this.cart().items?.map(x => x.productId) || [];
    const selected = new Set(this.selectedProductIds());

    if (selected.size === allIds.length) {
      // Deselect all
      selected.clear();
    } else {
      // Select all
      allIds.forEach(id => selected.add(id));
    }
    this.selectedProductIds.set(selected);
  }

  isSelected(productId: string): boolean {
    return this.selectedProductIds().has(productId);
  }

  isSelectAllChecked(): boolean {
    const allIds = this.cart().items?.map(x => x.productId) || [];
    return allIds.length > 0 && this.selectedProductIds().size === allIds.length;
  }

  getSelectedTotal(): number {
    return (
      this.cart().items?.reduce((total, item) => {
        return this.isSelected(item.productId) ? total + (item.totalPrice || 0) : total;
      }, 0) || 0
    );
  }

  updateQuantity(productId: string, newQuantity: number) {
    // 1. Lấy item trực tiếp từ Signal cart()
    const item = this.cart().items?.find(x => x.productId === productId);

    if (item) {
      // 2. Kiểm tra nếu tăng quá số lượng tồn kho (lúc này đã có item.stock)
      if (newQuantity > (item.stock || 0)) {
        this.toaster.warn(`Chỉ còn ${item.stock} máy trong kho`, 'Thông báo');
        return;
      }

      if (newQuantity < 1) return;

      // 3. Thực hiện cập nhật
      this.cartService.updateQuantity(productId, newQuantity).subscribe({
        next: () => {
          this.loadCart();
          this.cartState.loadCartCount();
        },
        error: () => this.toaster.error('Cập nhật thất bại'),
      });
    }
  }

  onManualQuantityChange(productId: string, value: string) {
    const newQty = parseInt(value);
    const item = this.cart().items.find(x => x.productId === productId);

    if (!item) return;

    // Logic kiểm tra tương tự như nút bấm
    if (isNaN(newQty) || newQty < 1) {
      this.updateQuantity(productId, 1);
    } else if (newQty > (item.stock || 999)) {
      this.toaster.warn(`Chỉ còn ${item.stock} máy trong kho`);
      this.updateQuantity(productId, item.stock);
    } else {
      this.updateQuantity(productId, newQty);
    }
  }

  removeItem(productId: string) {
    this.cartService.removeItem(productId).subscribe(() => {
      this.loadCart();
      this.cartState.loadCartCount();
      this.toaster.success('Đã xóa sản phẩm khỏi giỏ hàng');
    });
  }

  getSelectedProductIds(): string[] {
    return Array.from(this.selectedProductIds());
  }

  // Trong cart-page.ts

  clearCart() {
    // Hiển thị xác nhận để tránh xóa nhầm
    if (!confirm('Bạn có chắc chắn muốn xóa toàn bộ sản phẩm trong giỏ hàng không?')) {
      return;
    }

    // Gọi service để xóa (Giả sử bạn có hàm clearCart trong CartService)
    this.cartService.clearCart().subscribe({
      next: () => {
        this.loadCart(); // Tải lại giỏ hàng (sẽ về trống)
        this.cartState.loadCartCount(); // Cập nhật lại số lượng trên Navbar
        this.selectedProductIds.set(new Set()); // Reset danh sách chọn
        this.toaster.success('Đã xóa sạch giỏ hàng');
      },
      error: () => {
        this.toaster.error('Không thể xóa giỏ hàng, vui lòng thử lại');
      },
    });
  }
}
