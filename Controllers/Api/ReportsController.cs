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
    public class ReportsController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public ReportsController(UniNotesContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.Parse(userIdClaim ?? "0");
        }

        // POST: api/reports
        [HttpPost]
        public async Task<ActionResult<Report>> CreateReport([FromBody] CreateReportDto dto)
        {
            var userId = GetCurrentUserId();

            // Check if note exists
            var note = await _context.Notes.FindAsync(dto.NoteId);
            if (note == null)
            {
                return NotFound(new { message = "Note not found" });
            }

            // Check if report reason exists
            var reportReason = await _context.ReportReasons.FindAsync(dto.ReportReasonId);
            if (reportReason == null)
            {
                return NotFound(new { message = "Report reason not found" });
            }

            // Check if user already reported this note
            var existingReport = await _context.Reports
                .FirstOrDefaultAsync(r => r.UserId == userId && r.NoteId == dto.NoteId);

            if (existingReport != null)
            {
                return BadRequest(new { message = "You have already reported this note" });
            }

            var report = new Report
            {
                UserId = userId,
                NoteId = dto.NoteId,
                ReportReasonId = dto.ReportReasonId
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Report submitted successfully", reportId = report.Id });
        }

        // GET: api/reports (Admin only - you can add role-based authorization later)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Report>>> GetAllReports()
        {
            var reports = await _context.Reports
                .Include(r => r.Note)
                .Include(r => r.User)
                .Include(r => r.ReportReason)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(reports);
        }
    }

    public class CreateReportDto
    {
        public int NoteId { get; set; }
        public int ReportReasonId { get; set; }
    }
}
