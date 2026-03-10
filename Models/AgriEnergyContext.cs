using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AgriEnergyConnect.Models;

public partial class AgriEnergyContext : DbContext
{
    public AgriEnergyContext()
    {
    }

    public AgriEnergyContext(DbContextOptions<AgriEnergyContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<ShoppingCart> ShoppingCarts { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-IKNUD48;Initial Catalog=AgriEnergy;Integrated Security=True;Encrypt=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PK__Orders__C3905BAF611EF77A");

            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.Uuid)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("UUID");

            entity.HasOne(d => d.Uu).WithMany(p => p.Orders)
                .HasForeignKey(d => d.Uuid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Orders__UUID__4316F928");
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__products__B40CC6ED19C8FF59");

            entity.ToTable("products");

            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.Description)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.ImageUrl)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.Plant)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("plant");
            entity.Property(e => e.ProductName)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.TypeOfproduct)
                .HasMaxLength(225)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ShoppingCart>(entity =>
        {
            entity.HasKey(e => e.CartItemId).HasName("PK__Shopping__488B0B2A4DBE28A5");

            entity.ToTable("ShoppingCart");

            entity.Property(e => e.CartItemId).HasColumnName("CartItemID");
            entity.Property(e => e.IsPurchased).HasColumnName("isPurchased");
            entity.Property(e => e.OrderId).HasColumnName("OrderID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.Uuid)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("UUID");

            entity.HasOne(d => d.Order).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.OrderId)
                .HasConstraintName("FK__ShoppingC__Order__46E78A0C");

            entity.HasOne(d => d.Product).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK__ShoppingC__Produ__48CFD27E");

            entity.HasOne(d => d.Uu).WithMany(p => p.ShoppingCarts)
                .HasForeignKey(d => d.Uuid)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ShoppingCa__UUID__47DBAE45");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Uuid).HasName("PK__Users__65A475E70E167A0B");

            entity.Property(e => e.Uuid)
                .HasMaxLength(225)
                .IsUnicode(false)
                .HasColumnName("UUID");
            entity.Property(e => e.Email)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(225)
                .IsUnicode(false);
            entity.Property(e => e.Level).HasDefaultValue(1);
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
