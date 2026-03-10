using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace LaptopPC.Orders
{
    public interface IOrderAppService : IApplicationService
    {
        Task<OrderDto> PlaceOrderAsync(PlaceOrderDto input);
        Task<List<OrderDto>> GetMyOrdersAsync();
        Task<OrderDto> GetOrderAsync(Guid id);
        Task UpdateStatusAsync(Guid id, UpdateOrderStatusDto input);
        Task CancelMyOrderAsync(Guid id);
        Task<List<OrderDto>> GetListAsync();
        Task<PlaceOrderDto> GetDefaultCheckoutInfoAsync();
    }
}
