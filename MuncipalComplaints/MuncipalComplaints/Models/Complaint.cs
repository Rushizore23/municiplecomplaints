using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;

namespace MuncipalComplaints.Models
{
    public class Complaint
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        public string Status { get; set; } = "Pending";

        public DateTime CreatedOn { get; set; } = DateTime.Now;

        public string AdminRemarks { get; set; } = string.Empty;

        public string ImagePath { get; set; } = string.Empty;

        [NotMapped]
        public IFormFile? ImageFile { get; set; }  // For file upload only
    }
}
