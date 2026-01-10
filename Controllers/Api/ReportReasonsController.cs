using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Data;
using UniNotes_backend.Models;

namespace UniNotes_backend.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportReasonsController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public ReportReasonsController(UniNotesContext context)
        {
            _context = context;
        }

        // GET: api/reportreasons
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ReportReason>>> GetAll()
        {
            var reasons = await _context.ReportReasons
                .OrderBy(r => r.Id)
                .ToListAsync();

            return Ok(reasons);
        }
    }
}
