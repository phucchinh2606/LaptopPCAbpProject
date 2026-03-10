using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Orders
{
    public class Order : FullAuditedAggregateRoot<Guid>
    {
        public Guid UserId { get; private set; }
        public string ReceiverName { get; private set; }
        public string PhoneNumber { get; private set; }
        public ICollection<OrderItem> Items { get; private set; }
        public decimal TotalAmount => Items.Sum(x => x.TotalPrice);
        // Thông tin giao hàng
        public string ShippingAddress { get; private set; }
        public OrderStatus Status { get; private set; }
        public PaymentMethod PaymentMethod { get; private set; }

        protected Order() { }

        public Order(
            Guid id,
            Guid userId,
            string receiverName,
            string phoneNumber,
            string shippingAddress,
            PaymentMethod paymentMethod)
            : base(id)
        {
            UserId = userId;
            ReceiverName = receiverName;
            PhoneNumber = phoneNumber;
            ShippingAddress = shippingAddress;
            PaymentMethod = paymentMethod;
            Items = new Collection<OrderItem>();
        }

        public void AddOrderItem(
            Guid productId,
            string productName,
            decimal unitPrice,
            int quantity,
            string productImageUrl)
        {
            Items.Add(new OrderItem(
                Guid.NewGuid(), Id, productId, productName, unitPrice, quantity, productImageUrl));
        }

        public void ChangeStatus(OrderStatus newStatus)
        {
            if (Status == OrderStatus.Cancelled || Status == OrderStatus.Completed)
            {
                throw new Volo.Abp.BusinessException(
                    "Không thể thay đổi trạng thái của đơn hàng đã hoàn thành hoặc đã hủy.");
            }
            Status = newStatus;
        }

        public void Cancel()
        {
            if (Status == OrderStatus.Shipped || Status == OrderStatus.Completed)
            {
                throw new BusinessException("LaptopPC:OrderCannotBeCancelled")
                    .WithData("Status", Status);
            }
            if (Status == OrderStatus.Cancelled) return;
            Status = OrderStatus.Cancelled;
        }
    }
}
