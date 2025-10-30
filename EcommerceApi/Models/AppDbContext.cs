using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EcommerceApi.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoriee> Categoriees { get; set; }

    public virtual DbSet<Member> Members { get; set; }

    public virtual DbSet<PasswordResetToken> PasswordResetTokens { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<SubCategoriee> SubCategoriees { get; set; }

 
}
