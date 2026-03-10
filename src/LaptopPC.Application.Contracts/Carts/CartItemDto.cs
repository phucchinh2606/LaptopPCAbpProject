using System;

namespace LaptopPC.Carts
{
    public class CartItemDto
    {
        public Guid ProductId { get; set; }
        public string ProductName { get; set; } // Để hiển thị tên máy
        public string ImageUrl { get; set; }    // Để hiện ảnh trong giỏ
        public decimal Price { get; set; }      // Giá tại thời điểm xem giỏ
        public int Quantity { get; set; }
        public int Stock { get; set; }
        public decimal TotalPrice => Price * Quantity;
    }
}
