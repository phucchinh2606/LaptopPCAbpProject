import { mapEnumToOptions } from '@abp/ng.core';

export enum PaymentMethod {
  COD = 0,
  VNPAY = 1,
}

export const paymentMethodOptions = mapEnumToOptions(PaymentMethod);
