using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class registerdto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;

        [Required]
        [Compare("Password", ErrorMessage = "كلمة المرور وتأكيدها غير متطابقين.")]
        public string ConfirmPassword { get; set; } = null!;

        [Required]
        [StringLength(10)]
        [RegularExpression("Male|Female", ErrorMessage = "Gender must be 'Male' or 'Female'.")]

        public string Gender { get; set; } = null!;

        public IFormFile? ProfileImage { get; set; }
    }
}
