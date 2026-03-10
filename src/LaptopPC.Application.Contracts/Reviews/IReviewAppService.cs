using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace LaptopPC.Reviews
{
    public interface IReviewAppService : IApplicationService
    {
        // Lấy danh sách đánh giá của một sản phẩm
        Task<List<ReviewDto>> GetListByProductAsync(Guid productId);

        // Kiểm tra user hiện tại có thể đánh giá (đã mua hàng thành công và chưa đánh giá)
        Task<bool> GetCanReviewAsync(Guid productId);

        // Gửi đánh giá mới
        Task<ReviewDto> CreateAsync(CreateReviewDto input);

        // Chỉnh sửa đánh giá (chỉ được 1 lần)
        Task<ReviewDto> UpdateAsync(UpdateReviewDto input);

        // Xóa đánh giá (Dành cho Admin)
        Task DeleteAsync(Guid id);
    }
}
