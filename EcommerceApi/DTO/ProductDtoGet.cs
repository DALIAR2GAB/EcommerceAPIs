using EcommerceApi.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class ProductDtoGet
    {
        [Column("Name_")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [Column("Description_")]
        public string? Description { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal Price { get; set; }

        [StringLength(255)]
        public string? Imagep { get; set; }

        public int SubCategoryId { get; set; }

        [ForeignKey("SubCategoryId")]
        [InverseProperty("Products")]
        public virtual subcategorydto SubCategory { get; set; } = null!;
    }
}
