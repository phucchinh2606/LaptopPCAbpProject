using System;
using Volo.Abp.Domain.Entities;

namespace LaptopPC.Carts
{
    public class CartItem : Entity<Guid>
    {
        public Guid CartId { get; private set; }
        public Guid ProductId { get; private set; }
        public int Quantity { get; private set; }

        protected CartItem() { }

        public CartItem(Guid id, Guid cartId, Guid productId, int quantity) : base(id)
        {
            CartId = cartId;
            ProductId = productId;
            Quantity = quantity;
        }

        public void AddQuantity(int count)
        {
            Quantity += count;
        }

        public void ChangeQuantity(int newQuantity)
        {
            if (newQuantity <= 0) throw new ArgumentException("Số lượng phải lớn hơn 0");
            Quantity = newQuantity;
        }
    }
}