using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class Emailactivationdto
    {
        [StringLength(10)]
        public string? EmailCode { get; set; }
        public bool IsActive { get; set; }
    }
}
