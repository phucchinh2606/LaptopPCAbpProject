using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Categories
{
    public class Category : FullAuditedAggregateRoot<Guid>
    {
        public string Name { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }

        // Constructor cho ORM (EF Core)
        public Category() { }

        // Constructor chính để sử dụng trong code
        public Category(Guid id, string name, string description = null, string imageUrl = null)
            : base(id)
        {
            SetName(name); // Sử dụng phương thức để validate
            Description = description;
            ImageUrl = imageUrl;
        }

        // Logic nghiệp vụ: Đảm bảo tên không được trống
        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Tên danh mục không được để trống!");
            }
            Name = name;
        }
    }
}
