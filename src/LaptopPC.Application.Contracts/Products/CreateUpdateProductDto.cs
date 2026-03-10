using System;
using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Products
{
    public class CreateUpdateProductDto
    {
        [Required] public Guid CategoryId { get; set; }
        [Required][StringLength(128)] public string Name { get; set; }
        // Thêm Description với độ dài khớp với cấu hình DbContext
        [StringLength(512)]
        public string Description { get; set; }
        [Range(0, double.MaxValue)] public decimal Price { get; set; }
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
