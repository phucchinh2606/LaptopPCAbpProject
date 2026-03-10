import type { AddToCartDto, CartDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class CartService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  addToCart = (input: AddToCartDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/cart/to-cart',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  clearCart = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'POST',
      url: '/api/app/cart/clear-cart',
    },
    { apiName: this.apiName,...config });
  

  getCart = (config?: Partial<Rest.Config>) =>
    this.restService.request<any, CartDto>({
      method: 'GET',
      url: '/api/app/cart/cart',
    },
    { apiName: this.apiName,...config });
  

  removeItem = (productId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/cart/item/${productId}`,
    },
    { apiName: this.apiName,...config });
  

  updateQuantity = (productId: string, quantity: number, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'PUT',
      url: `/api/app/cart/quantity/${productId}`,
      params: { quantity },
    },
    { apiName: this.apiName,...config });
}