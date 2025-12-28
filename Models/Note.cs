using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class Note
    {
        public int Id { get; set; }
        
        [Required]
        public int UserId { get; set; }
        
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        
        [MaxLength(50)]
        public string? CourseCode { get; set; }
        
        public string? Summary { get; set; }
        public int ClassLevel { get; set; }   // 1-4
        public int Semester { get; set; }     // 1: Güz, 2: Bahar


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsShared { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual ICollection<File> Files { get; set; } = new List<File>();
    }
}


