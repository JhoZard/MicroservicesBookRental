using System.ComponentModel.DataAnnotations;

namespace Microservices.Backend.ProductAPI.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; } 
        public string Author { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; } = 0;
        public bool CanRental { get; set; } = true;
        public bool IsDeleted { get; set; }
    }
}
