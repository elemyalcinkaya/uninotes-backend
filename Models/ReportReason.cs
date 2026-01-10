using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class ReportReason
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string ReasonText { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<Report> Reports { get; set; } = new List<Report>();
    }
}
