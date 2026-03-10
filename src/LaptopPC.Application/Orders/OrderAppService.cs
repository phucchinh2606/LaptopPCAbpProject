using LaptopPC.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.Users;

namespace LaptopPC.Orders
{
    [Authorize]
    public class OrderAppService : ApplicationService, IOrderAppService
    {
        private readonly IRepository<Order, Guid> _orderRepository;
        private readonly OrderManager _orderManager;
        private readonly OrderMapper _orderMapper;
        private readonly IdentityUserManager _userManager;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OrderAppService> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public OrderAppService(
            OrderManager orderManager,
            OrderMapper orderMapper,
            IRepository<Order, Guid> orderRepository,
            IdentityUserManager userManager,
            IConfiguration configuration,
            ILogger<OrderAppService> logger,
            IHttpContextAccessor httpContextAccessor
            )
        {
            _orderManager = orderManager;
            _orderMapper = orderMapper;
            _orderRepository = orderRepository;
            _userManager = userManager;
            _configuration = configuration;
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task CancelMyOrderAsync(Guid id)
        {
            // 1. Lấy dữ liệu (Điều phối)
            var queryable = await _orderRepository.WithDetailsAsync(x => x.Items);
            var order = queryable.FirstOrDefault(x => x.Id == id);

            if (order == null)
            {
                throw new EntityNotFoundException(typeof(Order), id);
            }

            // 2. Kiểm tra quyền sở hữu (Security check vẫn nằm ở AppService là hợp lý)
            if (order.UserId != CurrentUser.GetId())
            {
                throw new UserFriendlyException("Bạn không có quyền hủy đơn hàng này.");
            }

            // 3. Ủy quyền xử lý nghiệp vụ cho Domain Service
            await _orderManager.CancelOrderAsync(order);

            // 4. Lưu thay đổi
            await _orderRepository.UpdateAsync(order);
        }

        [Authorize(LaptopPCPermissions.Orders.Default)] // Đảm bảo chỉ Admin mới gọi được API này
        public async Task<List<OrderDto>> GetListAsync()
        {
            // Lấy toàn bộ đơn hàng kèm theo Items của chúng
            var queryable = await _orderRepository.WithDetailsAsync(x => x.Items);
            var orders = await AsyncExecuter.ToListAsync(queryable);

            // Sắp xếp theo ngày mới nhất lên đầu
            var sortedOrders = orders.OrderByDescending(x => x.CreationTime).ToList();

            return _orderMapper.Map(sortedOrders);
        }

        public async Task<List<OrderDto>> GetMyOrdersAsync()
        {
            var userId = CurrentUser.GetId();

            // 1. Lấy IQueryable đã bao gồm Items (Eager Loading)
            var queryable = await _orderRepository.WithDetailsAsync(x => x.Items);

            // 2. Thực hiện lọc và lấy danh sách (Dùng LINQ trực tiếp trên queryable)
            var orders = queryable
                .Where(x => x.UserId == userId)
                .OrderByDescending(x => x.CreationTime)
                .ToList();

            // 3. Map sang DTO
            return orders.Select(order => _orderMapper.Map(order)).ToList();
        }

        public async Task<OrderDto> GetOrderAsync(Guid id)
        {
            var queryable = await _orderRepository.WithDetailsAsync(x => x.Items);
            var order = queryable.FirstOrDefault(x => x.Id == id);

            if (order == null)
            {
                throw new EntityNotFoundException(typeof(Order), id);
            }

            // ĐIỀU PHỐI BẢO MẬT: 
            // Nếu không phải Admin VÀ đơn hàng không thuộc về User hiện tại -> Chặn
            var isAdmin = await AuthorizationService.IsGrantedAsync(LaptopPCPermissions.Orders.Default);
            if (!isAdmin && order.UserId != CurrentUser.GetId())
            {
                throw new UserFriendlyException("Bạn không có quyền xem đơn hàng này.");
            }

            return _orderMapper.Map(order);
        }

        public async Task<OrderDto> PlaceOrderAsync(PlaceOrderDto input)
        {
            var userId = CurrentUser.GetId();

            // 1. Lấy thông tin chi tiết của User từ database
            var user = await _userManager.GetByIdAsync(userId);

            // 2. Ưu tiên lấy thông tin từ User Profile, nếu Profile trống mới lấy từ input
            // Hoặc nếu bạn muốn ép buộc dùng của User luôn thì bỏ qua input.ReceiverName
            // 1. Xử lý Tên người nhận (Đảm bảo không bao giờ null)
            string finalName = $"{user.Surname} {user.Name}".Trim();

            if (string.IsNullOrWhiteSpace(finalName))
            {
                finalName = user.UserName;
            }

            var finalPhone = user.PhoneNumber;
            if (string.IsNullOrWhiteSpace(finalPhone))
            {
                finalPhone = input.PhoneNumber;
            }

            if (string.IsNullOrWhiteSpace(finalPhone))
            {
                throw new UserFriendlyException("Số điện thoại không được để trống.");
            }

            // Địa chỉ: Thường IdentityUser không có sẵn trường Address mặc định 
            // Nếu bạn có mở rộng (ExtraProperties), hãy lấy từ đó. 
            // Nếu không, địa chỉ thường vẫn nên để người dùng nhập/chọn lúc đặt hàng.
            var finalAddress = input.ShippingAddress;

            // 3. Gọi Manager để tạo đơn
            var order = await _orderManager.PlaceOrderAsync(
                userId,
                finalName,
                finalPhone,
                finalAddress,
                input.SelectedProductIds,
                input.PaymentMethod
            );

            return _orderMapper.Map(order);
        }


        [Authorize(LaptopPCPermissions.Orders.UpdateStatus)]
        public async Task UpdateStatusAsync(Guid id, UpdateOrderStatusDto input)
        {
            // 1. Tìm đơn hàng
            var order = await _orderRepository.GetAsync(id);

            // 2. Cập nhật trạng thái (Trong thực tế bạn có thể thêm logic kiểm tra luồng trạng thái hợp lệ)
            // Ví dụ: Không thể chuyển từ "Đã hủy" sang "Đang giao"

            // Gọi hàm cập nhật trạng thái (Sẽ viết thêm hàm này vào Entity Order nếu muốn chặt chẽ)
            order.ChangeStatus(input.NewStatus);

            await _orderRepository.UpdateAsync(order);
        }

        public async Task<PlaceOrderDto> GetDefaultCheckoutInfoAsync()
        {
            var user = await _userManager.GetByIdAsync(CurrentUser.GetId());
            return new PlaceOrderDto
            {
                ReceiverName = user.UserName,
                PhoneNumber = user.PhoneNumber,
                ShippingAddress = "" // Địa chỉ để trống cho người dùng nhập thủ công
            };
        }
    }
}
