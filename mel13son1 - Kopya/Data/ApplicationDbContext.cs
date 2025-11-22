using Microsoft.EntityFrameworkCore;
using mel13.Models;

namespace mel13.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Product> Products { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<ProductDepartment> ProductDepartments { get; set; }
        public DbSet<ProductCat> ProductCats { get; set; }
        public DbSet<StockRow> StocksRow { get; set; }
        public DbSet<StockCheck> StockChecks { get; set; }





        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            

            modelBuilder.Entity<StockRow>()
                .HasKey(s => s.StocksRowId);

            modelBuilder.Entity<ProductDepartment>()
                .HasKey(pd => pd.ManageId);

            modelBuilder.Entity<ProductDepartment>()
                .HasOne(pd => pd.Product)
                .WithMany(p => p.ProductDepartments)
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductDepartment>()
                .HasOne(pd => pd.Department)
                .WithMany(d => d.ProductDepartments)
                .HasForeignKey(pd => pd.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);

            // 🔽 Seed Data (Başlangıç kategorileri)
            modelBuilder.Entity<ProductCat>().HasData(
                new ProductCat { ProductCatId = 1, CategoryName = "Kırtasiye" },
                new ProductCat { ProductCatId = 2, CategoryName = "Yiyecek" },
                new ProductCat { ProductCatId = 3, CategoryName = "İçecek" }
            );
        }
    }
}
