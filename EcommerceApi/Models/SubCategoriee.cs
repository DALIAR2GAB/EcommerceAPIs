using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public partial class SubCategoriee
{
    [Key]
    public int Id { get; set; }

    [Column("Name_")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    public int CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("SubCategoriees")]
    public virtual Categoriee Category { get; set; } = null!;

    [InverseProperty("SubCategory")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
