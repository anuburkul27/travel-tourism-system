using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TravelTourismManagementSystem.Models
{
    public class Booking
    {
        [Key]
        public int BookingId { get; set; }

        [Required]
        public string CustomerName { get; set; } = "";

        [Required]
        public int PackageId { get; set; }

        [ForeignKey("PackageId")]
        public Package? Package { get; set; }

        [Required]
        public int HotelId { get; set; }

        [ForeignKey("HotelId")]
        public Hotel? Hotel { get; set; }

        [Required]
        public int Persons { get; set; }

        [Required]
        public DateTime TravelDate { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = "Pending";
    }
}