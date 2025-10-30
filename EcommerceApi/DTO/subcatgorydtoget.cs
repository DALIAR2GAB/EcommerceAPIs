using EcommerceApi.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class subcatgorydtoget
    {
        [Column("Name_")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        [InverseProperty("SubCategoriees")]
        public virtual categorydto Category { get; set; } = null!;

        [InverseProperty("SubCategory")]
        public virtual ICollection<productdto3> Products { get; set; } 
    }
}
