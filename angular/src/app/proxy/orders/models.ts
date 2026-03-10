import type { OrderStatus } from './order-status.enum';
import type { PaymentMethod } from './payment-method.enum';

export interface OrderDto {
  id?: string;
  receiverName?: string;
  phoneNumber?: string;
  totalAmount?: number;
  shippingAddress?: string;
  status?: OrderStatus;
  creationTime?: string;
  items?: OrderItemDto[];
  paymentMethod?: PaymentMethod;
}

export interface OrderItemDto {
  productId?: string;
  productName?: string;
  unitPrice?: number;
  quantity?: number;
  totalPrice?: number;
  productImageUrl?: string;
}

export interface PlaceOrderDto {
  receiverName: string;
  phoneNumber: string;
  shippingAddress: string;
  note?: string;
  selectedProductIds?: string[];
  paymentMethod?: PaymentMethod;
}

export interface UpdateOrderStatusDto {
  newStatus?: OrderStatus;
}
