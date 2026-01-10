using System;
using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class Report
    {
        public int Id { get; set; }

        [Required]
        public int NoteId { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int ReportReasonId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual Note Note { get; set; } = null!;
        public virtual User User { get; set; } = null!;
        public virtual ReportReason ReportReason { get; set; } = null!;
    }
}
