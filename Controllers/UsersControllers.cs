using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Data;
using UniNotes_backend.Models;

namespace UniNotes_backend.Controllers
{
    public class UsersController(UniNotesContext context) : Controller
    {
        private readonly UniNotesContext _context = context;

        public async Task<IActionResult> Index()
        {
            var users = await _context.Users.ToListAsync();
            return View(users);
        }
    }
}
