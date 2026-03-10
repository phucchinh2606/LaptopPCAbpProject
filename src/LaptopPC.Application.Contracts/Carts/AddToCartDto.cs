using System;
using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Carts
{
    public class AddToCartDto
    {
        [Required]
        public Guid ProductId { get; set; }


        public int Quantity { get; set; }
    }
}
