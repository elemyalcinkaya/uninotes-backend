using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models.DTOs
{
    public class UpdateNoteDto
    {
        [MaxLength(200)]
        public string? Title { get; set; }

        [MaxLength(50)]
        public string? CourseCode { get; set; }

        public string? Summary { get; set; }
    }
}


