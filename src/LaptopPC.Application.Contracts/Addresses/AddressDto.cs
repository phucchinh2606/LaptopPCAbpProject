using System;
using Volo.Abp.Application.Dtos;

namespace LaptopPC.Addresses
{
    public class AddressDto : FullAuditedEntityDto<Guid>
    {
        public Guid UserId { get; set; }
        public string Province { get; set; }
        public string Ward { get; set; }
        public string Village { get; set; }
        public string StreetDetail { get; set; }
        public bool IsDefault { get; set; }

        // Thêm trường này để tiện hiển thị trên UI thành 1 chuỗi hoàn chỉnh
        public string FullAddress => $"{StreetDetail}, {Village}, {Ward}, {Province}";
    }
}
