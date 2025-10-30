using EcommerceApi.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class CatgoryDtoGet
    {
        [Column("Name_")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        [InverseProperty("Category")]
        public virtual ICollection<subcategorydto> SubCategoriees { get; set; } 
    }
}
