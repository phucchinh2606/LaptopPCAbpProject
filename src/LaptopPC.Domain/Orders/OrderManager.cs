using LaptopPC.Carts;
using LaptopPC.Products;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Domain.Services;

namespace LaptopPC.Orders
{
    public class OrderManager : DomainService
    {
        private readonly IRepository<Cart, Guid> _cartRepository;
        private readonly IRepository<Product, Guid> _productRepository;
        private readonly IRepository<Order, Guid> _orderRepository;

        public OrderManager(
            IRepository<Cart, Guid> cartRepository,
            IRepository<Product, Guid> productRepository,
            IRepository<Order, Guid> orderRepository)
        {
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
        }

        public async Task<Order> PlaceOrderAsync(
            Guid userId,
            string receiverName,  // Thêm tham số này
            string phoneNumber,   // Thêm tham số này
            string shippingAddress,
            List<Guid> selectedProductIds,
            PaymentMethod paymentMethod)
        {
            // 1. Lấy giỏ hàng kèm Items
            var queryable = await _cartRepository.WithDetailsAsync(x => x.Items);
            var cart = queryable.FirstOrDefault(x => x.UserId == userId);

            if (cart == null || !cart.Items.Any())
            {
                throw new UserFriendlyException("Giỏ hàng trống.");
            }

            // 2. Lọc ra các Items mà người dùng đã chọn
            var selectedItems = cart.Items
                .Where(x => selectedProductIds.Contains(x.ProductId))
                .ToList();

            if (!selectedItems.Any())
            {
                throw new UserFriendlyException("Vui lòng chọn ít nhất một sản phẩm để thanh toán.");
            }

            // Tạo đối tượng Order mới với đầy đủ thông tin người nhận
            var order = new Order(
                GuidGenerator.Create(),
                userId,
                receiverName,    // Đã khớp với Entity mới
                phoneNumber,     // Đã khớp với Entity mới
                shippingAddress,
                paymentMethod
            );

            foreach (var cartItem in selectedItems)
            {
                var product = await _productRepository.GetAsync(cartItem.ProductId);

                // 3. Trừ kho
                try
                {
                    product.AdjustStock(-cartItem.Quantity);
                }
                catch (BusinessException)
                {
                    throw new UserFriendlyException($"Sản phẩm '{product.Name}' không đủ tồn kho.");
                }

                // 4. Thêm vào Order (Lưu ý: truyền cả ảnh sản phẩm vào Item để hiển thị ở trang quản lý)
                order.AddOrderItem(
                    product.Id,
                    product.Name,
                    product.Price,
                    cartItem.Quantity,
                    product.ImageUrl
                );

                await _productRepository.UpdateAsync(product);

                // 5. Xóa những món đã đặt ra khỏi giỏ hàng
                cart.Items.Remove(cartItem);
            }

            await _orderRepository.InsertAsync(order);

            // Cập nhật lại giỏ hàng (chỉ còn lại những món KHÔNG được chọn)
            await _cartRepository.UpdateAsync(cart);

            return order;
        }

        public async Task CancelOrderAsync(Order order)
        {
            // 1. Thực hiện logic hủy bên trong Entity
            order.Cancel();

            // 2. Logic hoàn kho
            foreach (var item in order.Items)
            {
                var product = await _productRepository.GetAsync(item.ProductId);

                // Cộng lại số lượng vào kho
                product.AdjustStock(item.Quantity);

                await _productRepository.UpdateAsync(product);
            }
        }
    }
}
