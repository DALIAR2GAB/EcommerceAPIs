using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class subcategorydto
    {
        [Column("Name_")]
        [StringLength(100)]
        public string Name { get; set; } = null!;

        public int CategoryId { get; set; }
    }
}
