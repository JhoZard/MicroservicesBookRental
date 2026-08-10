using System.ComponentModel.DataAnnotations;

namespace Microservices.FrontEnd.Web.Models.ProductDto
{
    public class ProductDto
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public int Stock { get; set; }
        public bool CanRental { get; set; }
    }
}
