using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Dal_Repository.Models;

public partial class OurStoreContext : DbContext
{
    public OurStoreContext()
    {
    }

    public OurStoreContext(DbContextOptions<OurStoreContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Company> Companies { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Shopping> Shoppings { get; set; }

    public virtual DbSet<ShoppingDetail> ShoppingDetails { get; set; }

    public virtual DbSet<StoreSetting> StoreSettings { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=DESKTOP-SSNMLFD;Initial Catalog=Our_Store; Trusted_Connection=True;MultipleActiveResultSets=True;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PK__Categori__6DB281364EE24FB7");

            entity.Property(e => e.CategoryId).HasColumnName("Category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Category_Name");
        });

        modelBuilder.Entity<Company>(entity =>
        {
            entity.HasKey(e => e.CompanyId).HasName("PK__Companie__5F5EED5AE0A4B8BB");

            entity.Property(e => e.CompanyId).HasColumnName("Company_id");
            entity.Property(e => e.CompanyName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Company_Name");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustId).HasName("PK__Customer__7B8E5D0F3B9EFE41");

            entity.Property(e => e.CustId).HasColumnName("Cust_id");
            entity.Property(e => e.CustName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Cust_name");
            entity.Property(e => e.DateOfBirth)
                .HasColumnType("date")
                .HasColumnName("Date_of_birth");
            entity.Property(e => e.Email)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Phone)
                .HasMaxLength(20)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.ProdId).HasName("PK__Products__C55AC32B7BC49D96");

            entity.Property(e => e.ProdId).HasColumnName("Prod_id");
            entity.Property(e => e.CategoryId).HasColumnName("Category_id");
            entity.Property(e => e.CompanyId).HasColumnName("Company_id");
            entity.Property(e => e.Image).IsUnicode(false);
            entity.Property(e => e.LastDateUpdate)
                .HasColumnType("date")
                .HasColumnName("Last_date_update");
            entity.Property(e => e.ProdDesc)
                .HasMaxLength(400)
                .IsUnicode(false)
                .HasColumnName("Prod_desc");
            entity.Property(e => e.ProdName)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("Prod_name");
            entity.Property(e => e.QtyInInventory).HasColumnName("Qty_in_inventory");

            entity.HasOne(d => d.Category).WithMany(p => p.Products)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__Catego__3B75D760");

            entity.HasOne(d => d.Company).WithMany(p => p.Products)
                .HasForeignKey(d => d.CompanyId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Products__Compan__3C69FB99");
        });

        modelBuilder.Entity<Shopping>(entity =>
        {
            entity.HasKey(e => e.ShoppingId).HasName("PK__Shopping__3B37EC25189E3D55");

            entity.ToTable("Shopping");

            entity.Property(e => e.ShoppingId).HasColumnName("Shopping_id");
            entity.Property(e => e.CustId).HasColumnName("Cust_id");
            entity.Property(e => e.IsPayed).HasColumnName("Is_payed");
            entity.Property(e => e.Note).HasMaxLength(30);
            entity.Property(e => e.ShoppingDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("date")
                .HasColumnName("Shopping_date");
            entity.Property(e => e.SumToPay).HasColumnName("Sum_to_pay");
        });

        modelBuilder.Entity<ShoppingDetail>(entity =>
        {
            entity.HasKey(e => e.ShoppingDetailsId).HasName("PK__Shopping__57CBDDCF8FD0DAAA");

            entity.ToTable("Shopping_Details");

            entity.Property(e => e.ShoppingDetailsId).HasColumnName("Shopping_details_id");
            entity.Property(e => e.ProdId).HasColumnName("Prod_id");
            entity.Property(e => e.ShoppingId).HasColumnName("Shopping_id");

            entity.HasOne(d => d.Prod).WithMany(p => p.ShoppingDetails)
                .HasForeignKey(d => d.ProdId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Shopping___Prod___47DBAE45");

            entity.HasOne(d => d.Shopping).WithMany(p => p.ShoppingDetails)
                .HasForeignKey(d => d.ShoppingId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Shopping___Shopp__46E78A0C");
        });

        modelBuilder.Entity<StoreSetting>(entity =>
        {
            entity.HasKey(e => e.StoreId).HasName("PK__Store_se__A0F067191F6C2636");

            entity.ToTable("Store_settings");

            entity.Property(e => e.StoreId).HasColumnName("Store_id");
            entity.Property(e => e.BirthdayDiscount).HasColumnName("Birthday_discount");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
