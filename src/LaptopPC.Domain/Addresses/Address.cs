using System;
using Volo.Abp.Domain.Entities.Auditing;

namespace LaptopPC.Addresses
{
    public class Address : FullAuditedAggregateRoot<Guid>
    {
        public Guid UserId { get; set; }
        public string Province { get; set; } // Tỉnh/Thành phố
        public string Ward { get; set; }     // Phường/Xã
        public string Village { get; set; }     // Phường/Xã
        public string StreetDetail { get; set; } // Chi tiết
        public bool IsDefault { get; set; }

        public Address()
        {

        }
        public Address(Guid userId, string province, string ward, string village, string streetDetail, bool isDefault)
        {
            UserId = userId;
            Province = province;
            Ward = ward;
            Village = village;
            StreetDetail = streetDetail;
            IsDefault = isDefault;
        }
    }
}
