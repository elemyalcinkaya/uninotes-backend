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
    public class FavoritesController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public FavoritesController(UniNotesContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // GET: api/favorites/my
        [HttpGet("my")]
        public async Task<ActionResult<IEnumerable<Favorite>>> GetMyFavorites()
        {
            var userId = GetCurrentUserId();

            var favorites = await _context.Favorites
                .Include(f => f.Note)
                    .ThenInclude(n => n.User)
                .Where(f => f.UserId == userId)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return Ok(favorites);
        }

        // POST: api/favorites
        [HttpPost]
        public async Task<ActionResult<Favorite>> AddFavorite([FromBody] AddFavoriteDto dto)
        {
            var userId = GetCurrentUserId();

            // Check if already favorited
            var existingFavorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.NoteId == dto.NoteId);

            if (existingFavorite != null)
            {
                return BadRequest(new { message = "Note is already in favorites" });
            }

            // Check if note exists
            var note = await _context.Notes.FindAsync(dto.NoteId);
            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            var favorite = new Favorite
            {
                UserId = userId,
                NoteId = dto.NoteId
            };

            _context.Favorites.Add(favorite);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMyFavorites), new { id = favorite.Id }, favorite);
        }

        // DELETE: api/favorites/{noteId}
        [HttpDelete("{noteId}")]
        public async Task<IActionResult> RemoveFavorite(int noteId)
        {
            var userId = GetCurrentUserId();

            var favorite = await _context.Favorites
                .FirstOrDefaultAsync(f => f.UserId == userId && f.NoteId == noteId);

            if (favorite == null)
            {
                return NotFound(new { message = "Favorite not found" });
            }

            _context.Favorites.Remove(favorite);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // GET: api/favorites/check/{noteId}
        [HttpGet("check/{noteId}")]
        public async Task<ActionResult<bool>> CheckFavorite(int noteId)
        {
            var userId = GetCurrentUserId();

            var isFavorited = await _context.Favorites
                .AnyAsync(f => f.UserId == userId && f.NoteId == noteId);

            return Ok(isFavorited);
        }
    }

    public class AddFavoriteDto
    {
        public int NoteId { get; set; }
    }
}
