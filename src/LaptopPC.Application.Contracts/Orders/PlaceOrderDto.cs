using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Orders
{
    public class PlaceOrderDto
    {
        [Required]
        public string ReceiverName { get; set; } // Tên người nhận
        [Required]
        public string PhoneNumber { get; set; }  // Số điện thoại (Bắt buộc để shipper gọi)
        [Required]
        public string ShippingAddress { get; set; }
        public string Note { get; set; }          // Ghi chú giao hàng
        public List<Guid> SelectedProductIds { get; set; }

        public PaymentMethod PaymentMethod { get; set; }
    }
}
