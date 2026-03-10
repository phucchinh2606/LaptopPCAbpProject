using System;
using Volo.Abp.Domain.Entities;

namespace LaptopPC.Orders
{
    public class OrderItem : Entity<Guid>
    {
        public Guid OrderId { get; private set; }
        public Guid ProductId { get; private set; }

        // Lưu tên và giá tại thời điểm mua (Snapshot)
        public string ProductName { get; private set; }
        public decimal UnitPrice { get; private set; }
        public int Quantity { get; private set; }
        public string ProductImageUrl { get; private set; }
        public decimal TotalPrice => UnitPrice * Quantity;

        protected OrderItem() { }

        public OrderItem(Guid id, Guid orderId, Guid productId, string productName, decimal unitPrice, int quantity, string productImageUrl)
            : base(id)
        {
            OrderId = orderId;
            ProductId = productId;
            ProductName = productName;
            UnitPrice = unitPrice;
            Quantity = quantity;
            ProductImageUrl = productImageUrl;
        }
    }
}
