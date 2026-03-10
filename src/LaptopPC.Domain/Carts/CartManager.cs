using LaptopPC.Products;
using System;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace LaptopPC.Carts
{
    public class CartManager : DomainService
    {
        private readonly IRepository<Product, Guid> _productRepository;

        public CartManager(IRepository<Product, Guid> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task AddProductToCartAsync(Cart cart, Guid productId, int quantity)
        {
            // Kiểm tra số lượng phải > 0 ngay tại đây
            if (quantity <= 0)
            {
                throw new UserFriendlyException("Số lượng sản phẩm thêm vào phải lớn hơn 0!");
            }

            var product = await _productRepository.GetAsync(productId);

            var existingItem = cart.Items.FirstOrDefault(x => x.ProductId == productId);
            int totalRequestQuantity = (existingItem?.Quantity ?? 0) + quantity;

            if (product.Stock < totalRequestQuantity)
            {
                throw new UserFriendlyException($"Số lượng trong kho không đủ (Hiện có: {product.Stock})");
            }

            cart.AddProduct(productId, quantity);
        }

        public async Task UpdateCartItemQuantityAsync(Cart cart, Guid productId, int newQuantity)
        {
            // Kiểm tra số lượng âm ngay tại đây để báo lỗi thân thiện
            if (newQuantity <= 0)
            {
                throw new UserFriendlyException("Số lượng sản phẩm phải lớn hơn 0. Nếu muốn xóa, hãy chọn chức năng Xóa.");
            }

            var product = await _productRepository.GetAsync(productId);

            if (product.Stock < newQuantity)
            {
                throw new UserFriendlyException($"Không thể cập nhật. Kho chỉ còn {product.Stock} sản phẩm.");
            }

            cart.UpdateQuantity(productId, newQuantity);
        }
    }
}
