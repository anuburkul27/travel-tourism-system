using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace TravelTourismManagementSystem.Models
{
    public class Package
    {
        public int PackageId { get; set; }

        [Required]
        public string PackageName { get; set; } = string.Empty;

        [Required]
        public string Location { get; set; } = string.Empty;

        public string? Duration { get; set; }

        public decimal Price { get; set; }

        public string? Description { get; set; }

        public string? ImagePath { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }
}