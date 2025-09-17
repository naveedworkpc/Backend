using Microsoft.EntityFrameworkCore;
using AmazonSellerApi.Models;

namespace AmazonSellerApi.Data;

public class AmazonSellerContext : DbContext
{
    public AmazonSellerContext(DbContextOptions<AmazonSellerContext> options)
        : base(options)
    {
    }

    public DbSet<SKU> SKUs { get; set; }
    public DbSet<Bundletype> BundleTypes { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentImage> ComponentImages { get; set; }
    public DbSet<ComponentBundle> ComponentBundles { get; set; }
    public DbSet<SKUDetail> SKUDetails { get; set; }
    public DbSet<SkuBulkExecution> SKUBulkExecutions { get; set; }
    public DbSet<BatchProcess> BatchProcesses { get; set; }
    public DbSet<WorkTask> Tasks { get; set; }
    public DbSet<Priority> Priorities { get; set; }
    public DbSet<Workflow> Workflows { get; set; }
    public DbSet<AspNetUser> Users { get; set; }
    public DbSet<AspNetRole> Roles { get; set; }
    // public DbSet<AspNetUserRole> UserRoles { get; set; }
    public DbSet<AspNetUserClaim> UserClaims { get; set; }
    public DbSet<AspNetUserLogin> UserLogins { get; set; }
    public DbSet<UserDetail> UserDetails { get; set; }
    public DbSet<Seller> Sellers { get; set; }
    public DbSet<UserSeller> UserSellers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure SKUDetail composite key
        modelBuilder.Entity<SKUDetail>()
            .HasKey(sd => new { sd.SKUId, sd.ComponentId });

        // Configure ComponentBundle composite key
        modelBuilder.Entity<ComponentBundle>()
            .HasKey(cb => new { cb.ComponentId, cb.BundleTypeId });

        // Configure SKUDetail relationships
        modelBuilder.Entity<SKUDetail>()
            .HasOne(sd => sd.SKU)
            .WithMany(s => s.SKUDetails)
            .HasForeignKey(sd => sd.SKUId);

        modelBuilder.Entity<SKUDetail>()
            .HasOne(sd => sd.Component)
            .WithMany(c => c.SKUDetails)
            .HasForeignKey(sd => sd.ComponentId);

        modelBuilder.Entity<SKU>()
            .HasOne(s => s.BundleType)
            .WithMany(bt => bt.SKUs)
            .HasForeignKey(s => s.BundleTypeId);

        modelBuilder.Entity<Component>()
            .HasOne(c => c.Category)
            .WithMany(cat => cat.Components)
            .HasForeignKey(c => c.CategoryId);

        // SKU -> Seller relationship: use SellerKey (string) as the foreign key instead of an inferred SellerId
        modelBuilder.Entity<SKU>()
            .HasOne(s => s.Seller)
            .WithMany(seller => seller.SKUs)
            .HasForeignKey(s => s.SellerKey)
            .HasPrincipalKey(seller => seller.SellerKey)
            .HasConstraintName("FK_SKU_Seller_SellerKey");
    }
}