using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Products
{
    public class Product : FullAuditedAggregateRoot<Guid>
    {
        public Guid CategoryId { get; set; } // FK tới Category Aggregate
        public string Name { get; private set; }
        public string Description { get; set; }
        public int Stock { get; private set; }
        public decimal Price { get; private set; }
        public string ImageUrl { get; set; }
        public float AverageRating { get; private set; }
        public int ReviewCount { get; private set; }
        public string? Cpu { get; set; }
        public string? Ram { get; set; }
        public string? Ssd { get; set; }
        public string? Vga { get; set; }
        public string? Display { get; set; }
        public double Weight { get; set; }

        public Product() { }

        public Product(Guid id, Guid categoryId, string name, decimal price, int stock = 0)
            : base(id)
        {
            CategoryId = categoryId;
            SetName(name);
            SetPrice(price);
            Stock = stock;
        }

        public void SetName(string name)
        {
            Name = Check.NotNullOrWhiteSpace(name, nameof(name), maxLength: 128);
        }

        public void SetPrice(decimal price)
        {
            if (price < 0) throw new BusinessException("Price cannot be negative");
            Price = price;
        }

        public void AdjustStock(int quantity)
        {
            if (Stock + quantity < 0) throw new BusinessException("Inventory cannot be less than zero");
            Stock += quantity;
        }

        public void UpdateRating(int newRating)
        {
            // Công thức tính trung bình mới đơn giản
            AverageRating = ((AverageRating * ReviewCount) + newRating) / (ReviewCount + 1);
            ReviewCount++;
        }

        /// <summary>
        /// Cập nhật rating khi user chỉnh sửa đánh giá (thay thế điểm cũ bằng điểm mới)
        /// </summary>
        public void UpdateRatingForEdit(int oldRating, int newRating)
        {
            if (ReviewCount <= 0) return;
            var total = AverageRating * ReviewCount;
            total = total - oldRating + newRating;
            AverageRating = (float)total / ReviewCount;
        }
    }
}
