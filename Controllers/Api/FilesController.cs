using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using UniNotes_backend.Data;
using UniNotes_backend.Models;
using FileModel = UniNotes_backend.Models.File;

namespace UniNotes_backend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FilesController : ControllerBase
    {
        private readonly UniNotesContext _context;
        private readonly IWebHostEnvironment _environment;
        private const long MaxFileSize = 50 * 1024 * 1024; // 50 MB

        public FilesController(UniNotesContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        private int GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        private string GetUploadsPath()
        {
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
            if (!Directory.Exists(uploadsPath))
            {
                Directory.CreateDirectory(uploadsPath);
            }
            return uploadsPath;
        }

        // GET: api/files
        [HttpGet]
        public async Task<IActionResult> GetFiles([FromQuery] int? noteId = null)
        {
            var userId = GetUserId();
            
            IQueryable<FileModel> query;
            
            if (noteId.HasValue)
            {
                // Check if note is shared or belongs to user
                var note = await _context.Notes
                    .FirstOrDefaultAsync(n => n.Id == noteId && !n.IsDeleted);
                
                if (note == null)
                {
                    return NotFound(new { message = "Note not found" });
                }
                
                // Allow access if note is shared OR belongs to user
                if (note.IsShared || note.UserId == userId)
                {
                    query = _context.Files
                        .Where(f => f.NoteId == noteId && !f.IsDeleted);
                }
                else
                {
                    return Forbid();
                }
            }
            else
            {
                // No noteId specified - return only user's files
                query = _context.Files
                    .Where(f => f.UserId == userId && !f.IsDeleted);
            }

            var files = await query
                .OrderByDescending(f => f.CreatedAt)
                .Select(f => new
                {
                    f.Id,
                    f.NoteId,
                    f.Title,
                    f.FileUrl,
                    f.CreatedAt,
                    f.UpdatedAt
                })
                .ToListAsync();

            return Ok(files);
        }

        // POST: api/files/upload
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] IFormFile file, [FromForm] int? noteId = null, [FromForm] string? title = null)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "No file uploaded" });
            }

            if (file.Length > MaxFileSize)
            {
                return BadRequest(new { message = "File size exceeds maximum allowed size (50 MB)" });
            }

            var userId = GetUserId();

            // Verify note belongs to user if noteId is provided
            if (noteId.HasValue)
            {
                var note = await _context.Notes
                    .FirstOrDefaultAsync(n => n.Id == noteId && n.UserId == userId && !n.IsDeleted);

                if (note == null)
                {
                    return NotFound(new { message = "Note not found" });
                }
            }

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var uploadsPath = GetUploadsPath();
            var filePath = Path.Combine(uploadsPath, fileName);

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Save file metadata to database
            var fileEntity = new FileModel
            {
                UserId = userId,
                NoteId = noteId,
                Title = title ?? file.FileName,
                FileUrl = $"/uploads/{fileName}",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsDeleted = false
            };

            _context.Files.Add(fileEntity);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "File uploaded successfully",
                file = new
                {
                    fileEntity.Id,
                    fileEntity.NoteId,
                    fileEntity.Title,
                    fileEntity.FileUrl,
                    fileEntity.CreatedAt
                }
            });
        }

        // GET: api/files/download/5
        [HttpGet("download/{id}")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            var userId = GetUserId();
            var fileEntity = await _context.Files
                .Include(f => f.Note)
                .FirstOrDefaultAsync(f => f.Id == id && !f.IsDeleted);

            if (fileEntity == null)
            {
                return NotFound(new { message = "File not found" });
            }

            // Allow download if:
            // 1. File belongs to user, OR
            // 2. File's note is shared
            if (fileEntity.UserId != userId && (fileEntity.Note == null || !fileEntity.Note.IsShared))
            {
                return Forbid();
            }

            var filePath = Path.Combine(_environment.WebRootPath, fileEntity.FileUrl.TrimStart('/'));

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound(new { message = "File not found on server" });
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(filePath);
            return File(fileBytes, "application/octet-stream", fileEntity.Title);
        }

        // DELETE: api/files/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            var userId = GetUserId();
            var fileEntity = await _context.Files
                .FirstOrDefaultAsync(f => f.Id == id && f.UserId == userId && !f.IsDeleted);

            if (fileEntity == null)
            {
                return NotFound(new { message = "File not found" });
            }

            // Soft delete
            fileEntity.IsDeleted = true;
            fileEntity.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Optionally delete physical file
            var filePath = Path.Combine(_environment.WebRootPath, fileEntity.FileUrl.TrimStart('/'));
            if (System.IO.File.Exists(filePath))
            {
                try
                {
                    System.IO.File.Delete(filePath);
                }
                catch
                {
                    // Log error but don't fail the request
                }
            }

            return Ok(new { message = "File deleted successfully" });
        }
    }
}

