using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Data;
using UniNotes_backend.Models;
using UniNotes_backend.Models.DTOs;
using UniNotes_backend.Services;

namespace UniNotes_backend.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        private readonly UniNotesContext _context;
        private readonly ILogger<ContactController> _logger;
        private readonly IEmailService _emailService;

        public ContactController(UniNotesContext context, ILogger<ContactController> logger, IEmailService emailService)
        {
            _context = context;
            _logger = logger;
            _emailService = emailService;
        }

        // POST: api/contact/send
        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromBody] ContactMessageDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var contactMessage = new ContactMessage
                {
                    Name = dto.Name,
                    Email = dto.Email,
                    Subject = dto.Subject,
                    Message = dto.Message,
                    IsRead = false,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.ContactMessages.Add(contactMessage);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Contact message received from {dto.Email}");

                // Send email notification to admin
                await _emailService.SendContactNotificationAsync(dto.Name, dto.Email, dto.Subject, dto.Message);

                return Ok(new { message = "Message sent successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving contact message");
                return StatusCode(500, new { message = "An error occurred while sending your message" });
            }
        }

        // GET: api/contact/messages (Admin only - you can add authorization later)
        [HttpGet("messages")]
        public async Task<ActionResult<IEnumerable<ContactMessage>>> GetMessages()
        {
            try
            {
                var messages = await _context.ContactMessages
                    .OrderByDescending(m => m.CreatedAt)
                    .ToListAsync();

                return Ok(messages);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact messages");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        // PUT: api/contact/messages/{id}/mark-read (Admin only)
        [HttpPut("messages/{id}/mark-read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            try
            {
                var message = await _context.ContactMessages.FindAsync(id);
                if (message == null)
                {
                    return NotFound(new { message = "Message not found" });
                }

                message.IsRead = true;
                message.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return Ok(new { message = "Message marked as read" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking message as read");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }
}
