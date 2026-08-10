using System.ComponentModel.DataAnnotations;

namespace Microservices.Backend.CouponAPI.Models.Dto
{
    public class CouponDto
    {
        public int Id { get; set; }
        [Required]
        public string CouponCode { get; set; }
        [Required]
        public double DiscountAmount { get; set; }
        public int MinimunAmount { get; set; }
        public bool IsDeleted { get; set; }
    }
}
