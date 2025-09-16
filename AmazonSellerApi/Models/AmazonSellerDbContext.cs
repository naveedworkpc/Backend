using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AmazonSellerApi.Models;

public partial class AmazonSellerDbContext : DbContext
{
    public AmazonSellerDbContext()
    {
    }

    public AmazonSellerDbContext(DbContextOptions<AmazonSellerDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRole> AspNetRoles { get; set; }

    public virtual DbSet<AspNetUser> AspNetUsers { get; set; }

    public virtual DbSet<AspNetUserClaim> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogin> AspNetUserLogins { get; set; }

    public virtual DbSet<Batch> Batches { get; set; }

    public virtual DbSet<BatchProcess> BatchProcesses { get; set; }

    public virtual DbSet<BatchType> BatchTypes { get; set; }

    public virtual DbSet<BundleType_old> BundleType_olds { get; set; }

    public virtual DbSet<Bundletype> Bundletypes { get; set; }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Category_old> Category_olds { get; set; }

    public virtual DbSet<Component> Components { get; set; }

    public virtual DbSet<ComponentBundle> ComponentBundles { get; set; }

    public virtual DbSet<ComponentImage> ComponentImages { get; set; }

    public virtual DbSet<Component_old> Component_olds { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<SKU> SKUs { get; set; }

    public virtual DbSet<SKUDetail> SKUDetails { get; set; }

    public virtual DbSet<SKUDetail_33rd> SKUDetail_33rds { get; set; }

    public virtual DbSet<SKUDetail_Cardinal> SKUDetail_Cardinals { get; set; }

    public virtual DbSet<SKU_33rd> SKU_33rds { get; set; }

    public virtual DbSet<SKU_Cardinal> SKU_Cardinals { get; set; }

    public virtual DbSet<SchedularLog> SchedularLogs { get; set; }

    public virtual DbSet<Seller> Sellers { get; set; }

    public virtual DbSet<SkuBulkExecution> SkuBulkExecutions { get; set; }

    public virtual DbSet<Task> Tasks { get; set; }

    public virtual DbSet<UserDetail> UserDetails { get; set; }

    public virtual DbSet<UserSeller> UserSellers { get; set; }

    public virtual DbSet<Workflow> Workflows { get; set; }

    public virtual DbSet<__MigrationHistory> __MigrationHistories { get; set; }

    public virtual DbSet<history_store> history_stores { get; set; }

    public virtual DbSet<sku_20210225> sku_20210225s { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=.;Database=AmazonSellerDb;User Id=sa;Password=Qxcvb786;TrustServerCertificate=True;MultipleActiveResultSets=true");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.AspNetRoles");

            entity.Property(e => e.Id).HasMaxLength(128);
            entity.Property(e => e.Name).HasMaxLength(256);
        });

        modelBuilder.Entity<AspNetUser>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.AspNetUsers");

            entity.Property(e => e.Id).HasMaxLength(128);
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.LockoutEndDateUtc).HasColumnType("datetime");
            entity.Property(e => e.UserName).HasMaxLength(256);

            entity.HasMany(d => d.Roles).WithMany(p => p.Users)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRole",
                    r => r.HasOne<AspNetRole>().WithMany()
                        .HasForeignKey("RoleId")
                        .HasConstraintName("FK_dbo.AspNetUserRoles_dbo.AspNetRoles_RoleId"),
                    l => l.HasOne<AspNetUser>().WithMany()
                        .HasForeignKey("UserId")
                        .HasConstraintName("FK_dbo.AspNetUserRoles_dbo.AspNetUsers_UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId").HasName("PK_dbo.AspNetUserRoles");
                        j.ToTable("AspNetUserRoles");
                        j.IndexerProperty<string>("UserId").HasMaxLength(128);
                        j.IndexerProperty<string>("RoleId").HasMaxLength(128);
                    });
        });

        modelBuilder.Entity<AspNetUserClaim>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.AspNetUserClaims");

            entity.Property(e => e.UserId).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserClaims)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_dbo.AspNetUserClaims_dbo.AspNetUsers_UserId");
        });

        modelBuilder.Entity<AspNetUserLogin>(entity =>
        {
            entity.HasKey(e => new { e.LoginProvider, e.ProviderKey, e.UserId }).HasName("PK_dbo.AspNetUserLogins");

            entity.Property(e => e.LoginProvider).HasMaxLength(128);
            entity.Property(e => e.ProviderKey).HasMaxLength(128);
            entity.Property(e => e.UserId).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.AspNetUserLogins)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_dbo.AspNetUserLogins_dbo.AspNetUsers_UserId");
        });

        modelBuilder.Entity<Batch>(entity =>
        {
            entity.HasKey(e => e.id).HasName("PK__Batch__3213E83FB6AE49EF");

            entity.ToTable("Batch");

            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.ErrorDetail).IsUnicode(false);
            entity.Property(e => e.InsertDate).HasColumnType("datetime");
            entity.Property(e => e.ScheduleDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.batchTypeSpecificData)
                .HasMaxLength(200)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BatchProcess>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.BatchProcess");

            entity.ToTable("BatchProcess");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ExecutionDate).HasColumnType("datetime");
            entity.Property(e => e.StatusDescription)
                .HasMaxLength(50)
                .HasDefaultValue("SCHEDULED");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<BatchType>(entity =>
        {
            entity.HasKey(e => e.batchTypeID).HasName("PK__BatchTyp__510C869669AA9645");

            entity.ToTable("BatchType");

            entity.Property(e => e.BatchTypename)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<BundleType_old>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("BundleType_old");

            entity.Property(e => e.BundleTypeName).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Bundletype>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Bundletype");

            entity.Property(e => e.BundleTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.BundleTypeName).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Category");

            entity.Property(e => e.CategoryId).ValueGeneratedOnAdd();
            entity.Property(e => e.CategoryName).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Category_old>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Category_old");

            entity.Property(e => e.CategoryName).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Component>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Component");

            entity.Property(e => e.ComponentCost).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ComponentId).ValueGeneratedOnAdd();
            entity.Property(e => e.ComponentName).HasMaxLength(500);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ComponentBundle>(entity =>
        {
            entity.HasKey(e => new { e.ComponentId, e.BundleTypeId });

            entity.ToTable("ComponentBundle");

            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<ComponentImage>(entity =>
        {
            entity.HasKey(e => e.ImageId);

            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasMaxLength(255);
            entity.Property(e => e.ImageName).HasMaxLength(255);
            entity.Property(e => e.Path).HasMaxLength(255);
            entity.Property(e => e.Thumbnail).HasMaxLength(255);
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasMaxLength(255);
        });

        modelBuilder.Entity<Component_old>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("Component_old");

            entity.Property(e => e.ComponentCost).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.ComponentName).HasMaxLength(500);
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.ToTable("Priority");

            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Name).HasMaxLength(128);
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SKU>(entity =>
        {
            entity.ToTable("SKU");

            entity.Property(e => e.AmazonFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.SKUCode).HasMaxLength(500);
            entity.Property(e => e.SellerKey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasDefaultValueSql("(CONVERT([varchar](10),session_context(N'SELLER')))");
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ShippingFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SKUDetail>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SKUDetail");

            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.SKU).WithMany()
                .HasForeignKey(d => d.SKUId)
                .HasConstraintName("FK_SKUDetail_SKU");
        });

        modelBuilder.Entity<SKUDetail_33rd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SKUDetail_33rd");

            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
        });

        modelBuilder.Entity<SKUDetail_Cardinal>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SKUDetail_Cardinal");

            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
        });

        modelBuilder.Entity<SKU_33rd>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SKU_33rd");

            entity.Property(e => e.AmazonFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.SKUCode).HasMaxLength(500);
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ShippingFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalCost).HasColumnType("numeric(18, 4)");
        });

        modelBuilder.Entity<SKU_Cardinal>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SKU_Cardinal");

            entity.Property(e => e.AmazonFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.SKUCode).HasMaxLength(500);
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ShippingFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalCost).HasColumnType("numeric(18, 4)");
        });

        modelBuilder.Entity<SchedularLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.SchedularLog");

            entity.ToTable("SchedularLog");

            entity.Property(e => e.SceduledDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<Seller>(entity =>
        {
            entity.HasKey(e => e.SellerId).HasName("PK__Seller__7FE3DB81B66B7FE1");

            entity.ToTable("Seller");

            entity.Property(e => e.SellerId).ValueGeneratedNever();
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.SellerKey)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<SkuBulkExecution>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK_dbo.SkuBulkExecution");

            entity.ToTable("SkuBulkExecution");

            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ExecutionDate).HasColumnType("datetime");
            entity.Property(e => e.ProposedSellingPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StatusDescription)
                .HasMaxLength(50)
                .HasDefaultValue("SCHEDULED");
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Batch).WithMany(p => p.SkuBulkExecutions)
                .HasForeignKey(d => d.BatchId)
                .HasConstraintName("FK_dbo.SkuBulkExecution_dbo.BatchProcess_BatchId");

            entity.HasOne(d => d.Sku).WithMany(p => p.SkuBulkExecutions)
                .HasForeignKey(d => d.SkuId)
                .HasConstraintName("FK_dbo.SkuBulkExecution_dbo.SKU_SkuId");
        });

        modelBuilder.Entity<WorkTask>(entity =>
        {
            entity.ToTable("Task");

            entity.Property(e => e.AssignUserId).HasMaxLength(128);
            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDt).HasColumnType("datetime");
            entity.Property(e => e.DueDate).HasColumnType("datetime");
            entity.Property(e => e.Note).HasMaxLength(128);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDt).HasColumnType("datetime");
        });

        modelBuilder.Entity<UserDetail>(entity =>
        {
            entity.ToTable("UserDetail");

            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.CreatedBy).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(300);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.UpdatedAt).HasColumnType("datetime");
            entity.Property(e => e.UpdatedBy).HasMaxLength(200);
            entity.Property(e => e.UserId).HasMaxLength(128);

            entity.HasOne(d => d.User).WithMany(p => p.UserDetails)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserDetail_AspNetUsers");
        });

        modelBuilder.Entity<UserSeller>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__UserSell__1788CC4C6A32F308");

            entity.ToTable("UserSeller");

            entity.Property(e => e.UserId).HasMaxLength(128);

            entity.HasOne(d => d.Seller).WithMany(p => p.UserSellers)
                .HasForeignKey(d => d.SellerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_UserSeller_seller");

            entity.HasOne(d => d.User).WithOne(p => p.UserSeller)
                .HasForeignKey<UserSeller>(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_UserSeller_user");
        });

        modelBuilder.Entity<Workflow>(entity =>
        {
            entity.ToTable("Workflow");

            entity.Property(e => e.CreatedBy).HasMaxLength(128);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.UpdatedBy).HasMaxLength(128);
            entity.Property(e => e.UpdatedDate).HasColumnType("datetime");
        });

        modelBuilder.Entity<__MigrationHistory>(entity =>
        {
            entity.HasKey(e => new { e.MigrationId, e.ContextKey }).HasName("PK_dbo.__MigrationHistory");

            entity.ToTable("__MigrationHistory");

            entity.Property(e => e.MigrationId).HasMaxLength(150);
            entity.Property(e => e.ContextKey).HasMaxLength(300);
            entity.Property(e => e.ProductVersion).HasMaxLength(32);
        });

        modelBuilder.Entity<history_store>(entity =>
        {
            entity.HasKey(e => new { e.table_name, e.pk_date_dest })
                .HasName("history_store_primary")
                .IsClustered(false);

            entity.ToTable("history_store");

            entity.Property(e => e.table_name).HasMaxLength(50);
            entity.Property(e => e.pk_date_dest).HasMaxLength(400);
            entity.Property(e => e.pk_date_src).HasMaxLength(400);
            entity.Property(e => e.timemark).HasColumnType("datetime");
        });

        modelBuilder.Entity<sku_20210225>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("sku_20210225");

            entity.Property(e => e.AmazonFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ComponentCost).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.SKUCode).HasMaxLength(500);
            entity.Property(e => e.SKUId).ValueGeneratedOnAdd();
            entity.Property(e => e.SellerKey)
                .HasMaxLength(10)
                .IsUnicode(false);
            entity.Property(e => e.SellingPrice).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.ShippingFee).HasColumnType("numeric(18, 4)");
            entity.Property(e => e.TotalCost).HasColumnType("numeric(18, 4)");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
