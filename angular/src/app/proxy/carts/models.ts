
export interface AddToCartDto {
  productId: string;
  quantity?: number;
}

export interface CartDto {
  items?: CartItemDto[];
  totalAmount?: number;
}

export interface CartItemDto {
  productId?: string;
  productName?: string;
  imageUrl?: string;
  price?: number;
  quantity?: number;
  stock?: number;
  totalPrice?: number;
}
