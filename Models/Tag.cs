using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniNotes_backend.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public virtual ICollection<NoteTag> NoteTags { get; set; } = new List<NoteTag>();
    }
}
