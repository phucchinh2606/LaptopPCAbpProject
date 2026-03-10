using System;
using Volo.Abp.Application.Dtos;

namespace LaptopPC.Products
{
    public class GetProductListDto : PagedAndSortedResultRequestDto
    {
        // Thêm dấu ? để cho phép null, tránh lỗi validation khi không nhập gì
        public string? Filter { get; set; }
        public Guid? CategoryId { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
    }
}
