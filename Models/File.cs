using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class File
    {
        public int Id { get; set; }
        
        public int? NoteId { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(500)]
        public string FileUrl { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsDeleted { get; set; } = false;
        
        // Navigation properties
        public virtual Note? Note { get; set; }
        public virtual User User { get; set; } = null!;
    }
}


