using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Data;
using UniNotes_backend.Models;
using System.Security.Claims;

namespace UniNotes_backend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagsController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public TagsController(UniNotesContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/tags
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tag>>> GetAll()
        {
            var tags = await _context.Tags
                .OrderBy(t => t.Name)
                .ToListAsync();

            return Ok(tags);
        }

        // GET: api/tags/popular
        [HttpGet("popular")]
        public async Task<ActionResult<IEnumerable<object>>> GetPopular()
        {
            var popularTags = await _context.NoteTags
                .GroupBy(nt => nt.TagId)
                .Select(g => new
                {
                    TagId = g.Key,
                    Count = g.Count()
                })
                .OrderByDescending(x => x.Count)
                .Take(10)
                .Join(_context.Tags,
                    x => x.TagId,
                    t => t.Id,
                    (x, t) => new
                    {
                        Id = t.Id,
                        Name = t.Name,
                        Count = x.Count
                    })
                .ToListAsync();

            return Ok(popularTags);
        }

        // POST: api/tags/note/{noteId}
        [HttpPost("note/{noteId}")]
        [Authorize]
        public async Task<ActionResult> AddTagToNote(int noteId, [FromBody] AddTagDto dto)
        {
            var userId = GetCurrentUserId();

            // Check if note exists and belongs to user
            var note = await _context.Notes.FindAsync(noteId);
            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            if (note.UserId != userId)
            {
                return Forbid();
            }

            // Check if tag exists
            var tag = await _context.Tags.FindAsync(dto.TagId);
            if (tag == null)
            {
                return NotFound(new { message = "Tag not found" });
            }

            // Check if already tagged
            var existingNoteTag = await _context.NoteTags
                .FirstOrDefaultAsync(nt => nt.NoteId == noteId && nt.TagId == dto.TagId);

            if (existingNoteTag != null)
            {
                return BadRequest(new { message = "Tag already added to this note" });
            }

            var noteTag = new NoteTag
            {
                NoteId = noteId,
                TagId = dto.TagId
            };

            _context.NoteTags.Add(noteTag);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Tag added successfully" });
        }

        // DELETE: api/tags/note/{noteId}/{tagId}
        [HttpDelete("note/{noteId}/{tagId}")]
        [Authorize]
        public async Task<IActionResult> RemoveTagFromNote(int noteId, int tagId)
        {
            var userId = GetCurrentUserId();

            // Check if note exists and belongs to user
            var note = await _context.Notes.FindAsync(noteId);
            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            if (note.UserId != userId)
            {
                return Forbid();
            }

            var noteTag = await _context.NoteTags
                .FirstOrDefaultAsync(nt => nt.NoteId == noteId && nt.TagId == tagId);

            if (noteTag == null)
            {
                return NotFound(new { message = "Tag not found on this note" });
            }

            _context.NoteTags.Remove(noteTag);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class AddTagDto
    {
        public int TagId { get; set; }
    }
}
