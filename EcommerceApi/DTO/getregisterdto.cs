using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class getregisterdto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

    }
}
