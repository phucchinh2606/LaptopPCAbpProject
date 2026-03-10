using System;
using Volo.Abp.Application.Services;

namespace LaptopPC.Products
{
    public interface IProductAppService : ICrudAppService<
        ProductDto,
        Guid,
        GetProductListDto,
        CreateUpdateProductDto>
    { }
}
