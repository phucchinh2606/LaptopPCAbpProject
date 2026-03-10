import type { FullAuditedEntityDto } from '@abp/ng.core';

export interface CreateReviewDto {
  productId: string;
  rating?: number;
  comment?: string;
}

export interface ReviewDto extends FullAuditedEntityDto<string> {
  productId?: string;
  userId?: string;
  userName?: string;
  rating?: number;
  comment?: string;
  editCount?: number;
}

export interface UpdateReviewDto {
  id: string;
  rating?: number;
  comment?: string;
}
