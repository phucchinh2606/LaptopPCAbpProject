using System.Collections.Generic;
using System.Linq;

namespace LaptopPC.Carts
{
    public class CartDto
    {
        public List<CartItemDto> Items { get; set; } = new();
        public decimal TotalAmount => Items.Sum(x => x.TotalPrice);
    }
}
