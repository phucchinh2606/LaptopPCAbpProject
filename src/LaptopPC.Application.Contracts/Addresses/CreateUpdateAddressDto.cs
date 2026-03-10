using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Addresses
{
    public class CreateUpdateAddressDto
    {
        [Required]
        [StringLength(128)]
        public string Province { get; set; }

        [Required]
        [StringLength(128)]
        public string Ward { get; set; }

        [Required]
        [StringLength(128)]
        public string Village { get; set; }

        [Required]
        [StringLength(512)]
        public string StreetDetail { get; set; }

        public bool IsDefault { get; set; }
    }
}
