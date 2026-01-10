using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniNotes_backend.Data;
using UniNotes_backend.Models;

namespace UniNotes_backend.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly UniNotesContext _context;

        public CoursesController(UniNotesContext context)
        {
            _context = context;
        }

        // GET: api/Courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            return await _context.Courses.ToListAsync();
        }

        // GET: api/Courses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound();
            }

            return course;
        }

        // GET: api/Courses/ByClassLevel/1
        [HttpGet("ByClassLevel/{classLevel}")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesByClassLevel(int classLevel)
        {
            return await _context.Courses
                .Where(c => c.ClassLevel == classLevel)
                .OrderBy(c => c.Semester)
                .ThenBy(c => c.CourseCode)
                .ToListAsync();
        }

        // GET: api/Courses/ByClassLevelAndSemester/1/1
        [HttpGet("ByClassLevelAndSemester/{classLevel}/{semester}")]
        public async Task<ActionResult<IEnumerable<Course>>> GetCoursesByClassLevelAndSemester(int classLevel, int semester)
        {
            return await _context.Courses
                .Where(c => c.ClassLevel == classLevel && c.Semester == semester)
                .OrderBy(c => c.CourseCode)
                .ToListAsync();
        }

        // GET: api/Courses/Search/COM
        [HttpGet("Search/{searchTerm}")]
        public async Task<ActionResult<IEnumerable<Course>>> SearchCourses(string searchTerm)
        {
            return await _context.Courses
                .Where(c => c.CourseCode.Contains(searchTerm) || 
                           (c.CourseName != null && c.CourseName.Contains(searchTerm)))
                .OrderBy(c => c.ClassLevel)
                .ThenBy(c => c.Semester)
                .ThenBy(c => c.CourseCode)
                .ToListAsync();
        }
    }
}
