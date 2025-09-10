using System.ComponentModel.DataAnnotations.Schema;

namespace Proj1.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public string ImagePath { get; set; } = "/images/scooter.jpg";
        public virtual ICollection<User> Users { get; set; } = new List<User>();
        public virtual Category Category { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
    }
}
