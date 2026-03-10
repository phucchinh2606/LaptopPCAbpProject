import type { FullAuditedEntityDto, PagedAndSortedResultRequestDto } from '@abp/ng.core';

export interface CreateUpdateProductDto {
  categoryId: string;
  name: string;
  description?: string;
  price?: number;
  stock?: number;
  imageUrl?: string;
  cpu?: string | null;
  ram?: string | null;
  ssd?: string | null;
  vga?: string | null;
  display?: string | null;
  weight?: number;
}

export interface GetProductListDto extends PagedAndSortedResultRequestDto {
  filter?: string | null;
  categoryId?: string | null;
  minPrice?: number | null;
  maxPrice?: number | null;
}

export interface ProductDto extends FullAuditedEntityDto<string> {
  categoryId?: string;
  name?: string;
  description?: string;
  price?: number;
  stock?: number;
  imageUrl?: string;
  cpu?: string | null;
  ram?: string | null;
  ssd?: string | null;
  vga?: string | null;
  display?: string | null;
  weight?: number;
}
