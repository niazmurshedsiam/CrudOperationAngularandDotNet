using Api.Data;
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentController(AppDbContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IEnumerable<Student>> GetStudentAll()
        {
            var student = _context.Students.AsTracking().ToList();

            return student;
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(Student student)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            await _context.AddAsync(student);
            var result = await _context.SaveChangesAsync();
            if (result > 0)
            {
                return Ok();
            }
            else
            {
                return BadRequest();
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Student>> GetByStudent(int id)
        {
            var result = await _context.Students.FindAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }

        [HttpDelete("{id:int}")]

        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _context.Students.FindAsync(id);
            if (result is null)
            {
                return BadRequest();
            }
            _context.Remove(result);
            var res = await _context.SaveChangesAsync();
            if (res > 0)
            {
                return Ok("Student Delete Success");
            }
            return BadRequest("Unable to delete Student");
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, Student student)
        {
            var result = await _context.Students.FindAsync(id);
            if (result is null)
            {
                return BadRequest("Student Data Not Found.");
            }

            result.Name = student.Name;
            result.Address = student.Address;
            result.Email = student.Email;
            result.PhoneNumber = student.PhoneNumber;

            var res = await _context.SaveChangesAsync();
            if (res > 0)
            {
                return Ok("Student Data Updated Successfully.");
            }
            else
            {
                return BadRequest("Student Data Updated UnSuccessfully.");
            }
}
    }
}