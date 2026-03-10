import { AuthService, ConfigStateService } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, inject, OnInit, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { AddressService } from 'src/app/proxy/addresses/address.service';
import { AddressDto } from 'src/app/proxy/addresses/models';
import { OrderService } from 'src/app/proxy/orders/order.service';
import { OrderDto } from 'src/app/proxy/orders/models';
import { Navbar } from 'src/app/component/navbar/navbar';
import { Footer } from 'src/app/component/footer/footer';
import { ChangePasswordComponent, ManageProfileStateService } from '@abp/ng.account';
import { ProfileService } from '@abp/ng.account.core/proxy';

@Component({
  selector: 'app-profile-page',
  imports: [
    CommonModule,
    ReactiveFormsModule,
    Navbar,
    Footer,
    RouterModule,
    ChangePasswordComponent,
  ],
  templateUrl: './profile-page.html',
  styleUrl: './profile-page.scss',
})
export class ProfilePage implements OnInit {
  private readonly addressService = inject(AddressService);
  private readonly orderService = inject(OrderService);
  private readonly configState = inject(ConfigStateService);
  private readonly fb = inject(FormBuilder);
  private readonly toaster = inject(ToasterService);
  private readonly route = inject(ActivatedRoute);
  private readonly profileService = inject(ProfileService);
  private readonly manageProfileState = inject(ManageProfileStateService);

  currentUser = this.configState.getOne('currentUser');
  // State
  activeTab = signal<'profile' | 'address' | 'orders'>('profile');
  addresses = signal<AddressDto[]>([]);
  orders = signal<OrderDto[]>([]);
  isAddressFormOpen = signal(false);
  editingAddressId = signal<string | null>(null);

  // Form thông tin cá nhân (theo chuẩn ABP: User name*, Name, Surname, Email address*, Phone number)
  profileForm = this.fb.group({
    userName: ['', [Validators.required, Validators.maxLength(256)]],
    name: ['', [Validators.maxLength(64)]],
    surname: ['', [Validators.maxLength(64)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    phoneNumber: ['', [Validators.maxLength(16)]],
    concurrencyStamp: [''],
  });

  showChangePassword = signal<boolean>(false);
  showEditProfile = signal<boolean>(false);
  profileSaving = signal<boolean>(false);

  toggleEditProfile() {
    if (!this.showEditProfile()) {
      this.profileService.get().subscribe(profile => {
        this.profileForm.patchValue({
          userName: profile.userName ?? '',
          email: profile.email ?? '',
          name: profile.name ?? '',
          surname: profile.surname ?? '',
          phoneNumber: profile.phoneNumber ?? '',
          concurrencyStamp: profile.concurrencyStamp ?? '',
        });
        this.showChangePassword.set(false);
        this.showEditProfile.set(true);
      });
    } else {
      this.showEditProfile.set(false);
    }
  }

  saveProfile() {
    if (!this.profileForm.valid) return;
    const raw = this.profileForm.getRawValue();
    const input = {
      userName: raw.userName ?? '',
      name: raw.name ?? '',
      surname: raw.surname ?? '',
      email: raw.email ?? '',
      phoneNumber: raw.phoneNumber ?? '',
      concurrencyStamp: raw.concurrencyStamp ?? undefined,
    };
    this.profileSaving.set(true);
    this.profileService.update(input).subscribe({
      next: profile => {
        this.configState.refreshAppState();
        this.manageProfileState.setProfile(profile);
        this.showEditProfile.set(false);
        this.profileSaving.set(false);
        this.toaster.success('Đã cập nhật thông tin thành công');
      },
      error: () => {
        this.profileSaving.set(false);
      },
    });
  }

  // Hàm để bật/tắt form đổi mật khẩu. Load profile trước để hiển thị field Current password
  toggleChangePassword() {
    if (!this.showChangePassword()) {
      this.profileService.get().subscribe(profile => {
        this.manageProfileState.setProfile(profile);
        this.showEditProfile.set(false);
        this.showChangePassword.set(true);
      });
    } else {
      this.showChangePassword.set(false);
    }
  }

  // Form địa chỉ
  addressForm = this.fb.group({
    province: ['', Validators.required],
    ward: ['', Validators.required],
    village: ['', Validators.required],
    streetDetail: ['', Validators.required],
    isDefault: [false],
  });

  ngOnInit() {
    // Xử lý query params để chọn tab
    this.route.queryParams.subscribe(params => {
      if (params['tab']) {
        const tab = params['tab'];
        if (tab === 'orders' || tab === 'address' || tab === 'profile') {
          this.activeTab.set(tab);
        }
      }
    });

    this.loadAddresses();
    this.loadOrders();
  }

  loadAddresses() {
    this.addressService.getList({ maxResultCount: 10, skipCount: 0 }).subscribe(res => {
      this.addresses.set(res.items || []);
    });
  }

  loadOrders() {
    this.orderService.getMyOrders().subscribe(res => {
      this.orders.set(res || []);
    });
  }

  // Chức năng quản lý địa chỉ
  openAddressForm() {
    this.editingAddressId.set(null);
    this.addressForm.reset({ isDefault: false });
    this.isAddressFormOpen.set(true);
  }

  editAddress(address: AddressDto) {
    this.editingAddressId.set(address.id || null);
    // always provide boolean so checkbox reflects correctly
    this.addressForm.patchValue({
      province: address.province,
      ward: address.ward,
      village: address.village,
      streetDetail: address.streetDetail,
      isDefault: address.isDefault ?? false,
    });
    this.isAddressFormOpen.set(true);
  }

  saveAddress() {
    if (!this.addressForm.valid) return;

    const formValue = this.addressForm.value;
    const input = {
      province: formValue.province || '',
      ward: formValue.ward || '',
      village: formValue.village || '',
      streetDetail: formValue.streetDetail || '',
      isDefault: formValue.isDefault || false,
    };

    const addressId = this.editingAddressId();
    const request$ = addressId
      ? this.addressService.update(addressId, input)
      : this.addressService.create(input);

    request$.subscribe(res => {
      const savedId = addressId || res.id!;
      // if user marked this as default, call server endpoint to enforce it
      if (input.isDefault) {
        this.addressService.setDefaultAddress(savedId).subscribe(() => {
          this.loadAddresses();
        });
      } else {
        // simply reload list to reflect any change
        this.loadAddresses();
      }

      this.isAddressFormOpen.set(false);
      this.addressForm.reset();
      this.toaster.success(addressId ? 'Đã cập nhật địa chỉ' : 'Đã thêm địa chỉ mới');
    });
  }

  deleteAddress(id: string) {
    if (!confirm('Bạn có chắc chắn muốn xóa địa chỉ này?')) return;

    this.addressService.delete(id).subscribe(() => {
      this.loadAddresses();
      this.toaster.success('Đã xóa địa chỉ');
    });
  }

  setDefaultAddress(id: string) {
    this.addressService.setDefaultAddress(id).subscribe(() => {
      this.loadAddresses();
      this.toaster.success('Đã đặt địa chỉ mặc định');
    });
  }

  closeAddressForm() {
    this.isAddressFormOpen.set(false);
    this.addressForm.reset();
    this.editingAddressId.set(null);
  }

  cancelOrder(orderId: string) {
    if (!confirm('Bạn có chắc chắn muốn hủy đơn hàng này?')) return;

    this.orderService.cancelMyOrder(orderId).subscribe({
      next: () => {
        this.loadOrders();
        this.toaster.success('Đã hủy đơn hàng thành công');
      },
      error: err => {
        this.toaster.error('Không thể hủy đơn hàng này');
        console.error('Cancel order error:', err);
      },
    });
  }

  canCancelOrder(orderStatus: number): boolean {
    // Chỉ cho phép hủy đơn hàng ở trạng thái Placed (0) hoặc Confirmed (1)
    return orderStatus === 0 || orderStatus === 1;
  }
}
