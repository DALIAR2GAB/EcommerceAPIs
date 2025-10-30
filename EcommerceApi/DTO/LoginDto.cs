using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class LoginDto
    {
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; } = null!;
        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
