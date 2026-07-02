using System.ComponentModel.DataAnnotations;

namespace TravelTourismManagementSystem.Models
{
    public class Contact
    {
        [Key]
        public int ContactId { get; set; }

        public string Name { get; set; } = "";

        public string Email { get; set; } = "";

        public string Message { get; set; } = "";
    }
}