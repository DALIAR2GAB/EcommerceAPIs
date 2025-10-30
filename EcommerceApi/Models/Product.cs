using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public partial class Product
{
    [Key]
    public int Id { get; set; }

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
    public virtual SubCategoriee SubCategory { get; set; } = null!;
}
