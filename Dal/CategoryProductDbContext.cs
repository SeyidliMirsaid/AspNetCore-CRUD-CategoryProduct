using AspNetCore_CRUD_CategoryProduct.Models;
using Microsoft.EntityFrameworkCore;

namespace AspNetCore_CRUD_CategoryProduct.Dal
{
    public class CategoryProductDbContext : DbContext
    {
        public CategoryProductDbContext(DbContextOptions context) : base(context) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>()
                .HasOne(h => h.CategoryNav)
                .WithMany(w => w.Products)
                .HasForeignKey(f => f.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Category name unikal olsun
            modelBuilder.Entity<Category>()
                .HasIndex(o => o.Name)
                .IsUnique();

        }
    }
}
