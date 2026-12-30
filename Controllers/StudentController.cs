using Microsoft.AspNetCore.Mvc;
using MVCDbLatets.Data;
using MVCDbLatets.Models;
using Microsoft.EntityFrameworkCore;
namespace MVCDbLatets.Controllers
{
    public class StudentController : Controller
    {
      private readonly ApplicationDbContext _context;
        public StudentController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);  
        }
    }
}
