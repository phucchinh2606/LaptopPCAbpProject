import type { OrderDto, PlaceOrderDto, UpdateOrderStatusDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class OrderService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  cancelMyOrder = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: `/api/app/order/${id}/cancel-my-order`,
    },
    { apiName: this.apiName,...config });
  

  getDefaultCheckoutInfo = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, PlaceOrderDto>({
      method: 'GET',
      url: '/api/app/order/default-checkout-info',
    },
    { apiName: this.apiName,...config });
  

  getList = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, OrderDto[]>({
      method: 'GET',
      url: '/api/app/order',
    },
    { apiName: this.apiName,...config });
  

  getMyOrders = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, OrderDto[]>({
      method: 'GET',
      url: '/api/app/order/my-orders',
    },
    { apiName: this.apiName,...config });
  

  getOrder = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, OrderDto>({
      method: 'GET',
      url: `/api/app/order/${id}/order`,
    },
    { apiName: this.apiName,...config });
  

  placeOrder = (input: PlaceOrderDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, OrderDto>({
      method: 'POST',
      url: '/api/app/order/place-order',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  updateStatus = (id: string, input: UpdateOrderStatusDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'PUT',
      url: `/api/app/order/${id}/status`,
      body: input,
    },
    { apiName: this.apiName,...config });
}