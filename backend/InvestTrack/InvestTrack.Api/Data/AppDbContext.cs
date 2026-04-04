using InvestTrack.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace InvestTrack.Api.Data {
    public class AppDbContext : DbContext {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Asset> Assets { get; set; }
        public DbSet<PortfolioItem> PortfolioItems { get; set; }
        public DbSet<Operation> Operations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(entity => {
                entity.ToTable("users");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.Email)
                    .HasColumnName("email")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.PasswordHash)
                    .HasColumnName("password_hash")
                    .HasMaxLength(255)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Asset>(entity => {
                entity.ToTable("assets");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Ticker)
                    .HasColumnName("ticker")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(e => e.Name)
                    .HasColumnName("name")
                    .HasMaxLength(150)
                    .IsRequired();

                entity.Property(e => e.CurrentPrice)
                    .HasColumnName("current_price")
                    .HasPrecision(15, 2)
                    .IsRequired();

                entity.Property(e => e.Pl)
                    .HasColumnName("pl")
                    .HasPrecision(10, 2);

                entity.Property(e => e.Dy)
                    .HasColumnName("dy")
                    .HasPrecision(10, 2);

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at")
                    .IsRequired();

                entity.HasIndex(e => e.Ticker).IsUnique();
            });

            modelBuilder.Entity<PortfolioItem>(entity => {
                entity.ToTable("portfolio_items");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                entity.Property(e => e.AssetId)
                    .HasColumnName("asset_id")
                    .IsRequired();

                entity.Property(e => e.Quantity)
                    .HasColumnName("quantity")
                    .HasPrecision(15, 4)
                    .IsRequired();

                entity.Property(e => e.AveragePrice)
                    .HasColumnName("average_price")
                    .HasPrecision(15, 2)
                    .IsRequired();

                entity.Property(e => e.InvestedAmount)
                    .HasColumnName("invested_amount")
                    .HasPrecision(15, 2)
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                entity.Property(e => e.UpdatedAt)
                    .HasColumnName("updated_at")
                    .IsRequired();

                entity.HasOne(e => e.User)
                    .WithMany(u => u.PortfolioItems)
                    .HasForeignKey(e => e.UserId);

                entity.HasOne(e => e.Asset)
                    .WithMany(a => a.PortfolioItems)
                    .HasForeignKey(e => e.AssetId);
            });

            modelBuilder.Entity<Operation>(entity => {
                entity.ToTable("operations");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.UserId)
                    .HasColumnName("user_id")
                    .IsRequired();

                entity.Property(e => e.AssetId)
                    .HasColumnName("asset_id")
                    .IsRequired();

                entity.Property(e => e.OperationType)
                    .HasColumnName("operation_type")
                    .HasMaxLength(10)
                    .IsRequired();

                entity.Property(e => e.Quantity)
                    .HasColumnName("quantity")
                    .HasPrecision(15, 4)
                    .IsRequired();

                entity.Property(e => e.UnitPrice)
                    .HasColumnName("unit_price")
                    .HasPrecision(15, 2)
                    .IsRequired();

                entity.Property(e => e.TotalAmount)
                    .HasColumnName("total_amount")
                    .HasPrecision(15, 2)
                    .IsRequired();

                entity.Property(e => e.OperationDate)
                    .HasColumnName("operation_date")
                    .IsRequired();

                entity.Property(e => e.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                entity.HasOne(e => e.User)
                    .WithMany(u => u.Operations)
                    .HasForeignKey(e => e.UserId);

                entity.HasOne(e => e.Asset)
                    .WithMany(a => a.Operations)
                    .HasForeignKey(e => e.AssetId);
            });
        }
    }
}