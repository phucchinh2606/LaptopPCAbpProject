using System;
using System.Collections.Generic;

namespace LaptopPC.Orders
{
    public class OrderDto
    {
        public Guid Id { get; set; }
        public string ReceiverName { get; set; }
        public string PhoneNumber { get; set; }
        public decimal TotalAmount { get; set; }
        public string ShippingAddress { get; set; }
        public OrderStatus Status { get; set; }
        public DateTime CreationTime { get; set; }
        public List<OrderItemDto> Items { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
    }
}
