using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UniNotes_backend.Data;
using UniNotes_backend.Models;
using UniNotes_backend.Models.DTOs;

namespace UniNotes_backend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class NotesController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public NotesController(UniNotesContext context)
        {
            _context = context;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/notes/shared
        [HttpGet("shared")]
        public async Task<IActionResult> GetSharedNotes(
            [FromQuery] int? classLevel,
            [FromQuery] int? semester
        )
        {
            var query = _context.Notes
                .Include(n => n.User)
                .Include(n => n.Files)
                .Where(n => n.IsShared && !n.IsDeleted);

            if (classLevel.HasValue)
                query = query.Where(n => n.ClassLevel == classLevel);

            if (semester.HasValue)
                query = query.Where(n => n.Semester == semester);

            var notes = await query
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.CourseCode,
                    n.Summary,
                    n.CreatedAt,
                    ClassLevel = n.ClassLevel,
                    Grade = n.ClassLevel, // Alias for compatibility
                    Semester = n.Semester,
                    FileCount = n.Files.Count,
                    Files = n.Files.Select(f => new
                    {
                        f.Id,
                        FileName = f.Title,
                        OriginalName = f.Title
                    }).ToList(),
                    User = new
                    {
                        n.User.Id,
                        n.User.Name
                    },
                    SharedBy = new
                    {
                        n.User.Id,
                        n.User.Name
                    }
                })
                .ToListAsync();

            return Ok(notes);
        }

        // GET: api/notes/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNote(int id)
        {
            var note = await _context.Notes
                .Include(n => n.User)
                .Include(n => n.Files)
                .Where(n => n.Id == id && !n.IsDeleted)
                .Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.CourseCode,
                    n.Summary,
                    n.CreatedAt,
                    ClassLevel = n.ClassLevel,
                    Grade = n.ClassLevel,
                    Semester = n.Semester,
                    Files = n.Files.Where(f => !f.IsDeleted).Select(f => new
                    {
                        f.Id,
                        FileName = f.Title,
                        OriginalName = f.Title
                    }).ToList(),
                    User = new
                    {
                        n.User.Id,
                        n.User.Name
                    }
                })
                .FirstOrDefaultAsync();

            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            return Ok(note);
        }



        // POST: api/notes
        [HttpPost]
        public async Task<IActionResult> CreateNote([FromBody] CreateNoteDto dto)
        {
            var userId = GetUserId();

            var note = new Note
            {
                UserId = userId,
                Title = dto.Title,
                CourseCode = dto.CourseCode,
                Summary = dto.Summary,

                ClassLevel = dto.ClassLevel,   // ✅
                Semester = dto.Semester,       // ✅
                IsShared = dto.IsShared,

                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Notes.Add(note);
            await _context.SaveChangesAsync();

            return Ok(note);
        }


        // PUT: api/notes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, [FromBody] UpdateNoteDto updateNoteDto)
        {
            var userId = GetUserId();
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);

            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            if (!string.IsNullOrEmpty(updateNoteDto.Title))
                note.Title = updateNoteDto.Title;
            if (updateNoteDto.CourseCode != null)
                note.CourseCode = updateNoteDto.CourseCode;
            if (updateNoteDto.Summary != null)
                note.Summary = updateNoteDto.Summary;

            note.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new
            {
                note.Id,
                note.Title,
                note.CourseCode,
                note.Summary,
                note.CreatedAt,
                note.UpdatedAt
            });
        }
       

        // DELETE: api/notes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNote(int id)
        {
            var userId = GetUserId();
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId && !n.IsDeleted);

            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            // Soft delete
            note.IsDeleted = true;
            note.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Note deleted successfully" });
        }
        [HttpGet("my")]
        public async Task<IActionResult> GetMyNotes()
        {
            var userId = GetUserId(); 

            var notes = await _context.Notes
                .Where(n => n.UserId == userId && !n.IsDeleted)
                .Include(n => n.Files)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new
                {
                    n.Id,
                    n.Title,
                    n.CourseCode,
                    n.Summary,
                    n.CreatedAt,
                    n.IsShared,
                    n.ClassLevel,
                    n.Semester,
                    FileCount = n.Files.Count(f => !f.IsDeleted) 
                })
                .ToListAsync();

            return Ok(notes);
        }


    }
}


