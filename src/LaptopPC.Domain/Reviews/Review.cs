using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Reviews
{
    public class Review : FullAuditedEntity<Guid>
    {
        public Guid ProductId { get; private set; }
        public Guid UserId { get; private set; }
        public int Rating { get; private set; } // 1-5 sao
        public string Comment { get; set; }
        public int EditCount { get; private set; } // Số lần đã chỉnh sửa, tối đa 1 lần

        public Review()
        {
        }

        public Review(Guid id, Guid productId, Guid userId, int rating, string comment)
        : base(id)
        {
            ProductId = productId;
            UserId = userId;
            SetRating(rating);
            Comment = comment;
        }


        public void SetRating(int rating)
        {
            if (rating < 1 || rating > 5)
            {
                throw new BusinessException("LaptopPC:InvalidRating").WithData("Rating", rating);
            }
            Rating = rating;
        }

        /// <summary>
        /// Chỉnh sửa đánh giá, chỉ được phép 1 lần
        /// </summary>
        public void UpdateReview(int newRating, string newComment)
        {
            if (EditCount >= 1)
            {
                throw new BusinessException("LaptopPC:ReviewAlreadyEdited");
            }
            SetRating(newRating);
            Comment = newComment;
            EditCount++;
        }
    }
}
