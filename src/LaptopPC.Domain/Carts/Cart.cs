using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Carts
{
    public class Cart : FullAuditedAggregateRoot<Guid>
    {
        public Guid UserId { get; private set; } // Liên kết với người dùng
        public virtual ICollection<CartItem> Items { get; private set; }

        protected Cart()
        {
            Items = new Collection<CartItem>();
        }

        public Cart(Guid id, Guid userId) : base(id)
        {
            UserId = userId;
            Items = new Collection<CartItem>();
        }

        public void AddProduct(Guid productId, int count)
        {
            var existingItem = Items.FirstOrDefault(x => x.ProductId == productId);
            if (existingItem != null)
            {
                existingItem.AddQuantity(count);
            }
            else
            {
                Items.Add(new CartItem(Guid.NewGuid(), Id, productId, count));
            }
        }

        public void UpdateQuantity(Guid productId, int quantity)
        {
            var item = Items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                item.ChangeQuantity(quantity);
            }
        }
    }
}
