using LaptopPC.Products;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Users;

namespace LaptopPC.Carts
{
    [Authorize] // Chỉ người dùng đã đăng nhập mới có giỏ hàng
    public class CartAppService : ApplicationService, ICartAppService
    {
        private readonly IRepository<Cart, Guid> _cartRepository;
        private readonly IRepository<Product, Guid> _productRepository;
        private readonly CartManager _cartManager;

        public CartAppService(
            IRepository<Cart, Guid> cartRepository,
            IRepository<Product, Guid> productRepository,
            CartManager cartManager)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _cartManager = cartManager;
        }

        // 1. Lấy giỏ hàng của người dùng hiện tại
        public async Task<CartDto> GetCartAsync()
        {

            var cart = await GetOrCreateCartAsync();
            var dto = new CartDto();

            foreach (var item in cart.Items)
            {
                var product = await _productRepository.GetAsync(item.ProductId);
                dto.Items.Add(new CartItemDto
                {
                    ProductId = item.ProductId,
                    ProductName = product.Name,
                    ImageUrl = product.ImageUrl,
                    Price = product.Price,
                    Quantity = item.Quantity,
                    Stock = product.Stock
                });
            }

            return dto;
        }

        // 2. Thêm sản phẩm vào giỏ thông qua Manager
        public async Task AddToCartAsync(AddToCartDto input)
        {
            var cart = await GetOrCreateCartAsync();

            await _cartManager.AddProductToCartAsync(cart, input.ProductId, input.Quantity);

            await _cartRepository.UpdateAsync(cart);
        }

        // 3. Cập nhật số lượng thủ công thông qua Manager
        public async Task UpdateQuantityAsync(Guid productId, int quantity)
        {
            // Bỏ đoạn if (quantity <= 0) tự động xóa cũ đi

            var cart = await GetOrCreateCartAsync();

            // Gọi Manager để kiểm tra tồn kho và gọi Domain để thực thi logic
            // Lúc này nếu quantity < 0, hàm cart.UpdateQuantity sẽ bắn lỗi ArgumentException
            await _cartManager.UpdateCartItemQuantityAsync(cart, productId, quantity);

            await _cartRepository.UpdateAsync(cart);
        }

        // 4. Xóa một món hàng
        public async Task RemoveItemAsync(Guid productId)
        {
            var cart = await GetOrCreateCartAsync();

            // Xóa trực tiếp khỏi Collection (EF Core sẽ tự hiểu để xóa trong DB)
            var item = cart.Items.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cart.Items.Remove(item);
            }

            await _cartRepository.UpdateAsync(cart);
        }

        // 5. Xóa sạch giỏ hàng
        public async Task ClearCartAsync()
        {
            var cart = await GetOrCreateCartAsync();
            cart.Items.Clear();
            await _cartRepository.UpdateAsync(cart);
        }

        // Helper: Tìm hoặc tự tạo giỏ hàng mới cho User kèm Load Details
        private async Task<Cart> GetOrCreateCartAsync()
        {
            var userId = CurrentUser.GetId();

            // Sử dụng WithDetailsAsync để đảm bảo Items không bị null
            var queryable = await _cartRepository.WithDetailsAsync(x => x.Items);

            var cart = queryable.FirstOrDefault(x => x.UserId == userId);

            if (cart == null)
            {
                cart = new Cart(GuidGenerator.Create(), userId);
                await _cartRepository.InsertAsync(cart);
            }

            return cart;
        }
    }
}
