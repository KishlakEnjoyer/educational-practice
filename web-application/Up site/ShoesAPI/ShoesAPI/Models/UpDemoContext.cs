using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace ShoesAPI.Models;

public partial class UpDemoContext : DbContext
{
    private static UpDemoContext _context;
    public static UpDemoContext getContext
    {
        get
        {
            if (_context is null)
            {
                _context = new UpDemoContext();
            }

            return _context;
        }
    }
    public UpDemoContext()
    {
    }

    public UpDemoContext(DbContextOptions<UpDemoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cart> Carts { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Good> Goods { get; set; }

    public virtual DbSet<Manufacturer> Manufacturers { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderGood> OrderGoods { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<PickupPoint> PickupPoints { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<Unit> Units { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=up_demo", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.1.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Cart>(entity =>
        {
            entity.HasKey(e => new { e.UserEmail, e.GoodId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("carts");

            entity.HasIndex(e => e.GoodId, "fkcartgood_idx");

            entity.Property(e => e.UserEmail).HasColumnName("user_email");
            entity.Property(e => e.GoodId)
                .HasMaxLength(6)
                .HasColumnName("good_id");
            entity.Property(e => e.Count).HasColumnName("count");

            entity.HasOne(d => d.Good).WithMany(p => p.Carts)
                .HasForeignKey(d => d.GoodId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkcartgood");

            entity.HasOne(d => d.UserEmailNavigation).WithMany(p => p.Carts)
                .HasForeignKey(d => d.UserEmail)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fkcartuser");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.CategoryId).HasName("PRIMARY");

            entity.ToTable("categories");

            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.CategoryName)
                .HasMaxLength(255)
                .HasColumnName("category_name");
        });

        modelBuilder.Entity<Good>(entity =>
        {
            entity.HasKey(e => e.GoodArticle).HasName("PRIMARY");

            entity.ToTable("goods");

            entity.HasIndex(e => e.CategoryId, "fk_category_idx");

            entity.HasIndex(e => e.ManufacturerId, "fk_manu_idx");

            entity.HasIndex(e => e.SupplierId, "fk_supplier_idx");

            entity.HasIndex(e => e.UnitId, "fk_unit_idx");

            entity.Property(e => e.GoodArticle)
                .HasMaxLength(6)
                .HasColumnName("good_article");
            entity.Property(e => e.CategoryId).HasColumnName("category_id");
            entity.Property(e => e.GoodDescription)
                .HasColumnType("text")
                .HasColumnName("good_description");
            entity.Property(e => e.GoodDiscount).HasColumnName("good_discount");
            entity.Property(e => e.GoodImage)
                .HasColumnType("text")
                .HasColumnName("good_image");
            entity.Property(e => e.GoodName)
                .HasMaxLength(255)
                .HasColumnName("good_name");
            entity.Property(e => e.GoodPrice).HasColumnName("good_price");
            entity.Property(e => e.GoodStatus)
                .HasDefaultValueSql("'1'")
                .HasColumnName("good_status");
            entity.Property(e => e.GoodsActualCount).HasColumnName("goods_actual_count");
            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.UnitId).HasColumnName("unit_id");

            entity.HasOne(d => d.Category).WithMany(p => p.Goods)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("fk_category");

            entity.HasOne(d => d.Manufacturer).WithMany(p => p.Goods)
                .HasForeignKey(d => d.ManufacturerId)
                .HasConstraintName("fk_manu");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Goods)
                .HasForeignKey(d => d.SupplierId)
                .HasConstraintName("fk_supplier");

            entity.HasOne(d => d.Unit).WithMany(p => p.Goods)
                .HasForeignKey(d => d.UnitId)
                .HasConstraintName("fk_unit");
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.HasKey(e => e.ManufacturerId).HasName("PRIMARY");

            entity.ToTable("manufacturers");

            entity.Property(e => e.ManufacturerId).HasColumnName("manufacturer_id");
            entity.Property(e => e.ManufacturerName)
                .HasMaxLength(255)
                .HasColumnName("manufacturer_name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.OrderId).HasName("PRIMARY");

            entity.ToTable("orders");

            entity.HasIndex(e => e.PickupId, "fk_pickup_idx");

            entity.HasIndex(e => e.StatusId, "fk_status_idx");

            entity.HasIndex(e => e.UserEmail, "fk_user_idx");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.DeliverDate).HasColumnName("deliver_date");
            entity.Property(e => e.OrderCode)
                .HasMaxLength(3)
                .HasColumnName("order_code");
            entity.Property(e => e.OrderDate).HasColumnName("order_date");
            entity.Property(e => e.PickupId).HasColumnName("pickup_id");
            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.UserEmail).HasColumnName("user_email");

            entity.HasOne(d => d.Pickup).WithMany(p => p.Orders)
                .HasForeignKey(d => d.PickupId)
                .HasConstraintName("fk_pickup");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_status");

            entity.HasOne(d => d.UserEmailNavigation).WithMany(p => p.Orders)
                .HasForeignKey(d => d.UserEmail)
                .HasConstraintName("fk_user");
        });

        modelBuilder.Entity<OrderGood>(entity =>
        {
            entity.HasKey(e => new { e.OrderId, e.GoodArticle })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("order_goods");

            entity.HasIndex(e => e.GoodArticle, "fk_goods_order_idx");

            entity.HasIndex(e => e.OrderId, "fk_order_goods_idx");

            entity.Property(e => e.OrderId).HasColumnName("order_id");
            entity.Property(e => e.GoodArticle)
                .HasMaxLength(6)
                .HasColumnName("good_article");
            entity.Property(e => e.Count).HasColumnName("count");

            entity.HasOne(d => d.GoodArticleNavigation).WithMany(p => p.OrderGoods)
                .HasForeignKey(d => d.GoodArticle)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_goods_order");

            entity.HasOne(d => d.Order).WithMany(p => p.OrderGoods)
                .HasForeignKey(d => d.OrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_order_goods");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.StatusId).HasName("PRIMARY");

            entity.ToTable("order_statuses");

            entity.Property(e => e.StatusId).HasColumnName("status_id");
            entity.Property(e => e.StatusName)
                .HasMaxLength(255)
                .HasColumnName("status_name");
        });

        modelBuilder.Entity<PickupPoint>(entity =>
        {
            entity.HasKey(e => e.PickupId).HasName("PRIMARY");

            entity.ToTable("pickup_point");

            entity.Property(e => e.PickupId).HasColumnName("pickup_id");
            entity.Property(e => e.PickupCity)
                .HasMaxLength(255)
                .HasColumnName("pickup_city");
            entity.Property(e => e.PickupIndex)
                .HasMaxLength(6)
                .HasColumnName("pickup_index");
            entity.Property(e => e.PickupNumHouse)
                .HasMaxLength(6)
                .HasColumnName("pickup_num_house");
            entity.Property(e => e.PickupStreet)
                .HasMaxLength(255)
                .HasColumnName("pickup_street");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.RoleName)
                .HasMaxLength(255)
                .HasColumnName("role_name");
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.HasKey(e => e.SupplierId).HasName("PRIMARY");

            entity.ToTable("suppliers");

            entity.Property(e => e.SupplierId).HasColumnName("supplier_id");
            entity.Property(e => e.SupplierName)
                .HasMaxLength(255)
                .HasColumnName("supplier_name");
        });

        modelBuilder.Entity<Unit>(entity =>
        {
            entity.HasKey(e => e.UnitId).HasName("PRIMARY");

            entity.ToTable("units", tb => tb.HasComment("		"));

            entity.Property(e => e.UnitId).HasColumnName("unit_id");
            entity.Property(e => e.UnitName)
                .HasMaxLength(255)
                .HasColumnName("unit_name");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserMail).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.RoleId, "fk_role_idx");

            entity.Property(e => e.UserMail).HasColumnName("user_mail");
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .HasColumnName("last_name");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(300)
                .HasColumnName("password");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.Surname)
                .HasMaxLength(255)
                .HasColumnName("surname");

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_role");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
