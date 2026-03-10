using LaptopPC.Orders;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace LaptopPC.Reviews
{
    public class ReviewManager : DomainService
    {
        private readonly IRepository<Review, Guid> _reviewRepository;
        private readonly IRepository<Order, Guid> _orderRepository;

        public ReviewManager(
            IRepository<Review, Guid> reviewRepository,
            IRepository<Order, Guid> orderRepository)
        {
            _reviewRepository = reviewRepository;
            _orderRepository = orderRepository;
        }

        public async Task<Review> CreateReviewAsync(
            Guid userId,
            Guid productId,
            int rating,
            string comment)
        {
            // 1. NGHIỆP VỤ: Kiểm tra đơn hàng thành công
            // Phải có ít nhất 1 đơn hàng trạng thái Completed chứa sản phẩm này
            var hasPurchased = await _orderRepository.AnyAsync(o =>
                o.UserId == userId &&
                o.Status == OrderStatus.Completed &&
                o.Items.Any(i => i.ProductId == productId)
            );

            if (!hasPurchased)
            {
                throw new BusinessException("LaptopPC:ReviewBeforePurchaseNotAllowed")
                    .WithData("ProductId", productId);
            }

            // 2. NGHIỆP VỤ: Mỗi khách hàng chỉ được đánh giá 1 sản phẩm 1 lần
            var alreadyReviewed = await _reviewRepository.AnyAsync(r =>
                r.UserId == userId && r.ProductId == productId);

            if (alreadyReviewed)
            {
                throw new BusinessException("LaptopPC:AlreadyReviewed");
            }

            // 3. Khởi tạo Entity (Sử dụng constructor của Review)
            return new Review(
                GuidGenerator.Create(),
                productId,
                userId,
                rating,
                comment
            );
        }

        /// <summary>
        /// Kiểm tra user có thể đánh giá sản phẩm: đã mua hàng thành công và chưa đánh giá
        /// </summary>
        public async Task<bool> CanUserReviewAsync(Guid userId, Guid productId)
        {
            var hasPurchased = await _orderRepository.AnyAsync(o =>
                o.UserId == userId &&
                o.Status == OrderStatus.Completed &&
                o.Items.Any(i => i.ProductId == productId));

            if (!hasPurchased) return false;

            var alreadyReviewed = await _reviewRepository.AnyAsync(r =>
                r.UserId == userId && r.ProductId == productId);

            return !alreadyReviewed;
        }

        /// <summary>
        /// Chỉnh sửa đánh giá (chỉ được 1 lần). Trả về (Review, oldRating) để AppService cập nhật Product.
        /// </summary>
        public async Task<(Review Review, int OldRating)> UpdateReviewAsync(Guid reviewId, Guid userId, int newRating, string newComment)
        {
            var entity = await _reviewRepository.GetAsync(reviewId);
            if (entity.UserId != userId)
            {
                throw new BusinessException("LaptopPC:NotReviewOwner");
            }
            var oldRating = entity.Rating;
            entity.UpdateReview(newRating, newComment);
            return (entity, oldRating);
        }
    }
}
