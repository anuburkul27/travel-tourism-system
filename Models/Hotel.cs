using System.ComponentModel.DataAnnotations;

namespace TravelTourismManagementSystem.Models
{
    public class Hotel
    {
        public int HotelId { get; set; }

        [Required]
        public string HotelName { get; set; } = "";

        [Required]
        public string City { get; set; } = "";

        public decimal Price { get; set; }

        public int Rating { get; set; }

        public string ImagePath { get; set; } = "";
    }
}