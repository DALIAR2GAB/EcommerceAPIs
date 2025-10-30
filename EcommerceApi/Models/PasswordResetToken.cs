using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

[Table("PasswordResetToken")]
public partial class PasswordResetToken
{
    [Key]
    public int Id { get; set; }

    public int UserId { get; set; }

    [StringLength(100)]
    public string Token { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime Expiration { get; set; }

    public bool IsUsed { get; set; }

    [ForeignKey("UserId")]
    [InverseProperty("PasswordResetTokens")]
    public virtual Member User { get; set; } = null!;
}
