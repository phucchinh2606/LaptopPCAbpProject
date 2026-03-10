import { ToasterService } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { CartDto, CartService } from 'src/app/proxy/carts';
import { OrderService } from 'src/app/proxy/orders';
import { PaymentMethod } from 'src/app/proxy/orders/payment-method.enum';
import { AddressService } from 'src/app/proxy/addresses/address.service';
import { AddressDto } from 'src/app/proxy/addresses/models';
import { Navbar } from 'src/app/component/navbar/navbar';
import { Footer } from 'src/app/component/footer/footer';

@Component({
  selector: 'app-checkout-page',
  imports: [ReactiveFormsModule, CommonModule, Navbar, Footer],
  templateUrl: './checkout-page.html',
  styleUrl: './checkout-page.scss',
})
export class CheckoutPage implements OnInit {
  private readonly fb = inject(FormBuilder);
  private readonly orderService = inject(OrderService);
  private readonly cartService = inject(CartService);
  private readonly addressService = inject(AddressService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly toaster = inject(ToasterService);

  cart = signal<CartDto>({ items: [], totalAmount: 0 });
  addresses = signal<AddressDto[]>([]);
  selectedAddressId = signal<string>('');
  selectedAddress = signal<AddressDto | null>(null);
  selectedProductIds = signal<string[]>([]);
  receiverName = signal<string>('');
  receiverPhone = signal<string>('');

  ngOnInit() {
    // Read selectedIds from query parameters
    this.route.queryParams.subscribe(params => {
      if (params['selectedIds']) {
        this.selectedProductIds.set(params['selectedIds'].split(','));
      }
    });
    this.loadCartSummary();
    this.loadUserProfile();
    this.loadAddresses();
  }

  getFilteredCartItems() {
    const selectedIds = this.selectedProductIds();
    if (selectedIds.length === 0) return this.cart().items || [];
    return (this.cart().items || []).filter(item => selectedIds.includes(item.productId));
  }

  getFilteredTotal(): number {
    return this.getFilteredCartItems().reduce((sum, item) => sum + (item.totalPrice || 0), 0);
  }

  loadAddresses() {
    this.addressService.getList({ maxResultCount: 100, skipCount: 0 }).subscribe(res => {
      this.addresses.set(res.items || []);
      // auto-select default address
      const defaultAddr = (res.items || []).find(a => a.isDefault);
      if (defaultAddr) {
        this.selectedAddressId.set(defaultAddr.id || '');
        this.selectedAddress.set(defaultAddr);
        this.checkoutForm.patchValue({
          shippingAddress: this.formatAddress(defaultAddr),
        });
      }
    });
  }

  onAddressChange(addressId: string) {
    this.selectedAddressId.set(addressId);
    const selected = this.addresses().find(a => a.id === addressId);
    if (selected) {
      this.selectedAddress.set(selected);
      this.checkoutForm.patchValue({
        shippingAddress: this.formatAddress(selected),
      });
    }
  }

  private formatAddress(addr: AddressDto): string {
    return `${addr.streetDetail}, ${addr.village}, ${addr.ward}, ${addr.province}`;
  }

  loadUserProfile() {
    // Gọi hàm từ OrderService để lấy thông tin profile mặc định
    this.orderService.getDefaultCheckoutInfo().subscribe({
      next: info => {
        // Lưu thông tin người nhận vào signals
        this.receiverName.set(info.receiverName || '');
        this.receiverPhone.set(info.phoneNumber || '');
      },
      error: err => {
        console.error('Không thể lấy thông tin profile mặc định', err);
      },
    });
  }

  loadCartSummary() {
    this.cartService.getCart().subscribe(res => {
      this.cart.set(res);
    });
  }

  onSubmit() {
    if (this.checkoutForm.invalid) return;

    // Use only selected product IDs from query params
    const selectedIds = this.selectedProductIds();
    const productIds =
      selectedIds.length > 0 ? selectedIds : this.cart().items.map(x => x.productId);

    const payload = {
      ...this.checkoutForm.value,
      selectedProductIds: productIds,
      // Thông tin người nhận được lấy từ profile
      receiverName: this.receiverName(),
      phoneNumber: this.receiverPhone(),
    };

    this.orderService.placeOrder(payload as any).subscribe({
      next: () => {
        this.toaster.success('Đặt hàng thành công!', 'Thông báo');
        this.router.navigate(['/profile'], { queryParams: { tab: 'orders' } });
      },
      error: err => this.toaster.error('Có lỗi xảy ra, vui lòng thử lại.'),
    });
  }

  // Khai báo Enum để dùng ngoài HTML
  paymentMethods = PaymentMethod;

  checkoutForm = this.fb.group({
    shippingAddress: ['', Validators.required],
    paymentMethod: [PaymentMethod.COD, Validators.required],
    note: [''],
  });
}
