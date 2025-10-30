using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace EcommerceApi.DTO
{
    public class categorydto
    {
        [Column("Name_")]
        [StringLength(100)]
        public string Name { get; set; } 
    }
}
