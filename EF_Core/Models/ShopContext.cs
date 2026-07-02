using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_Core.Models
{
    internal class  ShopContext : DbContext
    {
        public static readonly ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddFilter(DbLoggerCategory.Query.Name, LogLevel.Information);
            builder.AddConsole();
        });
        private const string connectionString = 
            @"Data Source=192.168.1.4,1433;Initial Catalog=shopdata;User ID = sa;Password=123456";
           // @"Data Source=192.168.1.4,1433;Initial Catalog=data01;User ID = sa;Password=123456;Trusted_Connection=true;";
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseLoggerFactory(loggerFactory);
            optionsBuilder.UseSqlServer(connectionString);

            Console.WriteLine("OnConfiguring");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            Console.WriteLine("OnModelCreating");

            modelBuilder.Entity<Product>(entity =>
            {
                entity.ToTable("Sanpham");
                entity.HasKey(p => p.ProductId);
                entity.HasIndex(p => p.Price)
                      .HasName("index-sanpham-price");
                entity.HasOne(p => p.Category)
                      .WithMany()
                      .HasForeignKey("CategId")
                      .OnDelete(DeleteBehavior.Cascade)
                      .HasConstraintName("Fk_Sanpham_Category");

                entity.HasOne(p=>p.Category2)
                      .WithMany(c=>c.Products)
                      .HasForeignKey("CategId2")
                      .OnDelete(DeleteBehavior.NoAction)
                      .HasConstraintName("Fk_Sanpham_Category2");

                entity.Property(p => p.Name)
                      .HasColumnName("title")
                      .HasColumnType("nvarchar(60)")
                      .HasMaxLength(60)
                      .IsRequired(false)
                      .HasDefaultValue("Ten san pham mac dinh");
            });

            modelBuilder.Entity<CategoryDetail>(entity =>
            {
                entity.HasOne(d => d.category)
                      .WithOne(c=>c.categoryDetail)
                      .HasForeignKey<CategoryDetail>(c => c.CategoryDetailId)
                      .OnDelete(DeleteBehavior.Cascade);

            });
        }

        public DbSet<Product> products { get; set; }
        public DbSet<Category> categories { get; set; }
        public DbSet<CategoryDetail> CategoryDetail { get; set; }
    }
}
