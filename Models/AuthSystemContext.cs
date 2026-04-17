using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AuthSystem.Models;

public partial class AuthSystemContext : DbContext
{
    public AuthSystemContext()
    {
    }

    public AuthSystemContext(DbContextOptions<AuthSystemContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SignUp> SignUps { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SignUp>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__SignUp__3214EC07E90002B1");

            entity.ToTable("SignUp");

            entity.HasIndex(e => e.Email, "UQ__SignUp__A9D105343E09926C").IsUnique();

            entity.Property(e => e.Email)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Img)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Paswd)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UserName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
