using System.ComponentModel.DataAnnotations;

namespace TravelTourismManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }

        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string Mobile { get; set; }

        public string Role { get; set; } = "User";
    }
}