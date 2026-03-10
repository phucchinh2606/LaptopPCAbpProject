using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Categories
{
    public class CreateUpdateCategoryDto
    {
        [Required] // Bắt buộc nhập, tương ứng với .IsRequired()
        [StringLength(128)] // Tương ứng với .HasMaxLength(128)
        public string Name { get; set; }

        [StringLength(512)] // Tương ứng với .HasMaxLength(512)
        public string Description { get; set; }

        [StringLength(256)] // Tương ứng với .HasMaxLength(256)
        public string ImageUrl { get; set; }
    }
}
