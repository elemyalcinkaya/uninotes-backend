using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models.DTOs
{
    public class CreateNoteDto
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? CourseCode { get; set; }
        public bool IsShared { get; set; }

        public string? Summary { get; set; }
        public int ClassLevel { get; set; } 
        public int Semester { get; set; }
    }
}


