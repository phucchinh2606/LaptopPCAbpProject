using System;
using Volo.Abp.Application.Dtos;

namespace LaptopPC.Products
{
    public class ProductDto : FullAuditedEntityDto<Guid>
    {
        public Guid CategoryId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public string ImageUrl { get; set; }
        public string? Cpu { get; set; }
        public string? Ram { get; set; }
        public string? Ssd { get; set; }
        public string? Vga { get; set; }
        public string? Display { get; set; }
        public double Weight { get; set; }

    }
}
