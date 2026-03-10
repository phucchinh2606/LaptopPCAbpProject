import type { FullAuditedEntityDto } from '@abp/ng.core';

export interface CategoryDto extends FullAuditedEntityDto<string> {
  name?: string;
  description?: string;
  imageUrl?: string;
}

export interface CreateUpdateCategoryDto {
  name: string;
  description?: string;
  imageUrl?: string;
}
