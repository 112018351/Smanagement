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

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _context.Students.ToListAsync();
            return View(students);  
        }

        // Display Create Student form
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateStudent(Student student)
        {
         if(ModelState.IsValid)
            
            {
             var std =  _context.Add(student);
               await _context.SaveChangesAsync();
                return RedirectToAction(nameof(GetAllStudents));
            }
          return View(student);
        }
    }
}
