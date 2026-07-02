using System.ComponentModel.DataAnnotations;

namespace TravelTourismManagementSystem.Models
{
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        public string UserName { get; set; } = "";

        public string Comment { get; set; } = "";

        public int Rating { get; set; }
    }
}