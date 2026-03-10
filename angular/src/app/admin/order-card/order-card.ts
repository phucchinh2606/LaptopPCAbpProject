import { CommonModule } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { OrderDto } from 'src/app/proxy/orders/models';
import { OrderStatus } from 'src/app/proxy/orders/order-status.enum';
import { PaymentMethod } from 'src/app/proxy/orders/payment-method.enum';
import { Order } from '../order/order';

@Component({
  selector: 'app-order-card',
  imports: [CommonModule],
  templateUrl: './order-card.html',
  styleUrl: './order-card.scss',
})
export class OrderCard {
  // Nhận dữ liệu đơn hàng từ component cha
  order = input.required<OrderDto>();

  // Phát sự kiện cập nhật trạng thái lên cha
  statusChange = output<{ id: string; status: OrderStatus }>();

  orderStatus = OrderStatus;

  getStatusText(status: OrderStatus): string {
    const map = {
      [OrderStatus.Placed]: 'Mới đặt',
      [OrderStatus.Confirmed]: 'Đã xác nhận',
      [OrderStatus.Shipped]: 'Đang giao',
      [OrderStatus.Completed]: 'Hoàn thành',
      [OrderStatus.Cancelled]: 'Đã hủy',
    };
    return map[status] || 'Không xác định';
  }

  getPaymentMethodText(method: PaymentMethod): string {
    const map = {
      [PaymentMethod.COD]: 'Tiền mặt (COD)',
      [PaymentMethod.VNPAY]: 'VNPAY',
    };
    return map[method] ?? 'Khác';
  }

  getStatusClass(status: OrderStatus) {
    switch (status) {
      case OrderStatus.Placed:
        return 'bg-warning text-dark';
      case OrderStatus.Confirmed:
        return 'bg-info text-white';
      case OrderStatus.Shipped:
        return 'bg-primary text-white';
      case OrderStatus.Completed:
        return 'bg-success text-white';
      case OrderStatus.Cancelled:
        return 'bg-danger text-white';
      default:
        return 'bg-secondary text-white';
    }
  }

  onUpdateStatus(status: OrderStatus) {
    this.statusChange.emit({ id: this.order().id!, status });
  }
}
