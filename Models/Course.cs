using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class Course
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string CourseCode { get; set; } = string.Empty;
        
        [MaxLength(200)]
        public string? CourseName { get; set; }
        
        [Required]
        public int ClassLevel { get; set; }  // 1-4 for year level
        
        [Required]
        public int Semester { get; set; }    // 1: Güz (Fall), 2: Bahar (Spring)
        
        public bool IsElective { get; set; } = false;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
