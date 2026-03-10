import type { CreateReviewDto, ReviewDto, UpdateReviewDto } from './models';
import { RestService, Rest } from '@abp/ng.core';
import { Injectable, inject } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class ReviewService {
  private restService = inject(RestService);
  apiName = 'Default';
  

  create = (input: CreateReviewDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ReviewDto>({
      method: 'POST',
      url: '/api/app/review',
      body: input,
    },
    { apiName: this.apiName,...config });
  

  delete = (id: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, void>({
      method: 'DELETE',
      url: `/api/app/review/${id}`,
    },
    { apiName: this.apiName,...config });
  

  getCanReview = (productId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, boolean>({
      method: 'GET',
      url: `/api/app/review/can-review/${productId}`,
    },
    { apiName: this.apiName,...config });
  

  getListByProduct = (productId: string, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ReviewDto[]>({
      method: 'GET',
      url: `/api/app/review/by-product/${productId}`,
    },
    { apiName: this.apiName,...config });
  

  update = (input: UpdateReviewDto, config?: Partial<Rest.Config>) =>
    this.restService.request<any, ReviewDto>({
      method: 'PUT',
      url: '/api/app/review',
      body: input,
    },
    { apiName: this.apiName,...config });
}