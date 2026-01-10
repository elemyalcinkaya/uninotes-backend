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
    [Authorize]
    public class DownloadsController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public DownloadsController(UniNotesContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // POST: api/downloads
        [HttpPost]
        public async Task<ActionResult<Download>> TrackDownload([FromBody] TrackDownloadDto dto)
        {
            var userId = GetCurrentUserId();

            // Verify note and file exist
            var note = await _context.Notes.FindAsync(dto.NoteId);
            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            var file = await _context.Files.FindAsync(dto.FileId);
            if (file == null)
            {
                return NotFound(new { message = "File not found" });
            }

            var download = new Download
            {
                UserId = userId,
                NoteId = dto.NoteId,
                FileId = dto.FileId
            };

            _context.Downloads.Add(download);
            await _context.SaveChangesAsync();

            return Ok(download);
        }

        // GET: api/downloads/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<Download>>> GetMyDownloads()
        {
            var userId = GetCurrentUserId();

            var downloads = await _context.Downloads
                .Include(d => d.Note)
                .Include(d => d.File)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DownloadedAt)
                .ToListAsync();

            return Ok(downloads);
        }
    }

    public class TrackDownloadDto
    {
        public int NoteId { get; set; }
        public int FileId { get; set; }
    }
}
