import { ListService, PagedResultDto } from '@abp/ng.core';
import { ToasterService } from '@abp/ng.theme.shared';
import { CommonModule } from '@angular/common';
import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { OrderDto } from 'src/app/proxy/orders/models';
import { OrderStatus, orderStatusOptions } from 'src/app/proxy/orders/order-status.enum';
import { OrderService } from 'src/app/proxy/orders/order.service';
import { PaymentMethod } from 'src/app/proxy/orders/payment-method.enum';
import { OrderCard } from '../order-card/order-card';

@Component({
  selector: 'app-order',
  imports: [CommonModule, OrderCard],
  templateUrl: './order.html',
  styleUrl: './order.scss',
})
export class Order implements OnInit {
  private readonly orderService = inject(OrderService);
  private readonly toaster = inject(ToasterService);

  orders = signal<OrderDto[]>([]);
  orderStatus = OrderStatus;
  paymentMethods = PaymentMethod;
  searchTerm = signal<string>(''); // Signal lưu từ khóa tìm kiếm

  ngOnInit() {
    this.loadOrders();
  }

  loadOrders() {
    // Sử dụng getList() từ order.service.ts
    this.orderService.getList().subscribe({
      next: (res: any) => {
        // Xử lý cả trường hợp ABP trả về PagedResultDto hoặc mảng trực tiếp
        const data = res.items ?? res;
        this.orders.set(data);
      },
      error: err => {
        this.toaster.error('Không thể tải danh sách đơn hàng');
        console.error(err);
      },
    });
  }

  updateStatus(id: string, status: OrderStatus) {
    this.orderService.updateStatus(id, { newStatus: status }).subscribe(() => {
      this.toaster.success('Cập nhật trạng thái thành công');
      this.loadOrders();
    });
  }

  handleStatusChange(event: { id: string; status: OrderStatus }) {
    this.updateStatus(event.id, event.status);
  }

  // Tạo một danh sách đã được lọc tự động dựa trên searchTerm
  filteredOrders = computed(() => {
    const term = this.searchTerm().toLowerCase().trim();
    if (!term) return this.orders();

    return this.orders().filter(
      order =>
        // Tìm theo mã đơn hàng (8 ký tự đầu hoặc toàn bộ)
        order.id?.toLowerCase().includes(term) ||
        // Tìm thêm theo tên khách hàng để tăng trải nghiệm
        order.receiverName?.toLowerCase().includes(term),
    );
  });

  // Hàm xử lý khi người dùng nhập vào ô tìm kiếm
  onSearch(event: any) {
    this.searchTerm.set(event.target.value);
  }
}
