using System;
using Volo.Abp.Application.Dtos;

namespace LaptopPC.Reviews
{
    public class ReviewDto : FullAuditedEntityDto<Guid>
    {
        public Guid ProductId { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } // Hiển thị tên người đánh giá
        public int Rating { get; set; }
        public string Comment { get; set; }
        public int EditCount { get; set; } // Số lần đã chỉnh sửa (tối đa 1)
    }
}
