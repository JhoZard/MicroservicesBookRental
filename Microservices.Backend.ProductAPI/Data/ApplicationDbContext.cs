
using Microservices.Backend.ProductAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Microservices.Backend.ProductAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Product>().HasData(new Product
            {
                Id = 1,
                Name = "La odisea",
                Price = 35.0,
                Author = "Homero",
                Description = "narra el largo viaje de regreso del héroe Odiseo (Ulises) a su hogar en Ítaca tras la guerra de Troya",
                Category = "Poema Epico",
                Stock = 12,
                CanRental = true,
                IsDeleted = false

            });

        }
    }
}
