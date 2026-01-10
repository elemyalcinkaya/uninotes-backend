using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class NoteTag
    {
        public int Id { get; set; }

        [Required]
        public int NoteId { get; set; }

        [Required]
        public int TagId { get; set; }

        // Navigation properties
        public virtual Note Note { get; set; } = null!;
        public virtual Tag Tag { get; set; } = null!;
    }
}
