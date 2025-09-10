using Microsoft.EntityFrameworkCore;

namespace Proj1.Models
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "Server=DESKTOP-2EVQL6G\\SQLEXPRESS;Database=Final;Trusted_Connection=True;TrustServerCertificate=True;";
            optionsBuilder.UseSqlServer(connectionString);

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            var categories = new List<Category>
{
    new Category { Id = 1, Name = "Electronics", Description = "Devices and gadgets" },
    new Category { Id = 2, Name = "Clothing", Description = "Men and women fashion" },
    new Category { Id = 3, Name = "Books", Description = "Educational and entertainment books" }
};


            var users = new List<User>
{
    new User { Id = 1, Fname = "Ahmed", Lname = "Ali", Email = "ahmed@example.com", Password = "123456" },
    new User { Id = 2, Fname = "Sara", Lname = "Mohamed", Email = "sara@example.com", Password = "123456" },
    new User { Id = 3, Fname = "Omar", Lname = "Hassan", Email = "omar@example.com", Password = "123456" }
};


            var products = new List<Product>
{
    new Product { Id = 1, Title = "Laptop", Price = 15000, Description = "Gaming Laptop", Quantity = 5, ImagePath = "/images/ss1.jpg", CategoryId = 1 },
    new Product { Id = 2, Title = "T-Shirt", Price = 200, Description = "Cotton T-Shirt", Quantity = 20, ImagePath = "/images/ss2.jpg", CategoryId = 2 },
    new Product { Id = 3, Title = "Novel", Price = 100, Description = "Romantic Novel", Quantity = 15, ImagePath = "/images/novel.jpg", CategoryId = 3 }
};


            modelBuilder.Entity<Category>().HasData(categories);
            modelBuilder.Entity<User>().HasData(users);
            modelBuilder.Entity<Product>().HasData(products);

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }
    }
}
