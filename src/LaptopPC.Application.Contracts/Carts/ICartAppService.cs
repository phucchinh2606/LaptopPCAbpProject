using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace LaptopPC.Carts
{
    public interface ICartAppService : IApplicationService
    {
        // Lấy giỏ hàng của người dùng hiện tại
        Task<CartDto> GetCartAsync();

        // Thêm sản phẩm hoặc tăng số lượng
        Task AddToCartAsync(AddToCartDto input);

        // Cập nhật số lượng thủ công (nhập số vào ô quantity)
        Task UpdateQuantityAsync(Guid productId, int quantity);

        // Xóa một món hàng khỏi giỏ
        Task RemoveItemAsync(Guid productId);

        // Xóa sạch giỏ hàng
        Task ClearCartAsync();
    }
}
