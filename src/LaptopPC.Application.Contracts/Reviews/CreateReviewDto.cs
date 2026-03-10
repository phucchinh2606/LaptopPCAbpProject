using System;
using System.ComponentModel.DataAnnotations;

namespace LaptopPC.Reviews
{
    public class CreateReviewDto
    {
        [Required]
        public Guid ProductId { get; set; }

        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(2000)]
        public string Comment { get; set; }
    }
}
