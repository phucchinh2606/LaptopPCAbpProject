import type { FullAuditedEntityDto } from '@abp/ng.core';

export interface AddressDto extends FullAuditedEntityDto<string> {
  userId?: string;
  province?: string;
  ward?: string;
  village?: string;
  streetDetail?: string;
  isDefault?: boolean;
  fullAddress?: string;
}

export interface CreateUpdateAddressDto {
  province: string;
  ward: string;
  village: string;
  streetDetail: string;
  isDefault?: boolean;
}
