using System.ComponentModel.DataAnnotations;

namespace Proj1.Models
{
    public class User
    {
        public int Id { get; set; }
        [StringLength(12, ErrorMessage = "First name cannot be longer than 12 characters.", MinimumLength = 4)]
        public string Fname { get; set; }
        [StringLength(12, ErrorMessage = "First name cannot be longer than 12 characters.", MinimumLength = 4)]
        public string Lname { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
        [Required]
        public string Password { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
