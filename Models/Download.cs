using System;
using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class Download
    {
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        public int NoteId { get; set; }

        [Required]
        public int FileId { get; set; }

        public DateTime DownloadedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual Note Note { get; set; } = null!;
        public virtual File File { get; set; } = null!;
    }
}
