using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public partial class Categoriee
{
    [Key]
    public int Id { get; set; }

    [Column("Name_")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [InverseProperty("Category")]
    public virtual ICollection<SubCategoriee> SubCategoriees { get; set; } = new List<SubCategoriee>();
}
