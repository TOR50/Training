using System.ComponentModel.DataAnnotations;

namespace BusinessLogicLayer.Models
{
    public class Users
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Name is required")] // Example of Validation
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }
    }
}