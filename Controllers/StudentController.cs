using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstAPI.Data;
using MyFirstAPI.Models;

namespace MyFirstAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly FirstAPIcontext _context;
        public StudentController(FirstAPIcontext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            if (student.GPA < 0 || student.GPA > 4)
                return BadRequest("GPA should be between 0 and 4");
            if (student.EnrollmentDate > DateTime.Now)
                return BadRequest("enrollments cannot be in the future");
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return StatusCode(201, student);

        }
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudents()
        {
            List<Student> students = await _context.Students
                .Where(student => !student.IsDeleted)
                .ToListAsync();
            return Ok(students);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentByID(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(s => s.ID == id && !s.IsDeleted);

            if (student == null)
                return NotFound();
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> updateStudent(int ID, Student updatedStudent)
        {
            if (ID != updatedStudent.ID)
                return BadRequest();
            var existingStudent = await _context.Students
                .FirstOrDefaultAsync(student => student.ID == ID && !student.IsDeleted);
            if (updatedStudent.GPA < 0 || updatedStudent.GPA > 4)
                return BadRequest("Gpa must be between 0 and 4");
            if (updatedStudent.EnrollmentDate > DateTime.Now)
                return BadRequest("enrollment date should not be in the future");
            if (existingStudent == null)
                return NotFound();

            existingStudent.FirstName = updatedStudent.FirstName;
            existingStudent.LastName = updatedStudent.LastName;
            existingStudent.Major = updatedStudent.Major;
            existingStudent.GPA = updatedStudent.GPA;
            existingStudent.EnrollmentDate = updatedStudent.EnrollmentDate;

            await _context.SaveChangesAsync();

            return NoContent();

        }
        [HttpPatch("{id}")]
        public async Task<IActionResult> patchStudent(int id, Student patchStudent)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(student => student.ID == id && !student.IsDeleted);
            if (student == null)
                return NotFound();
            if (patchStudent.Major != null)
            {
                student.Major = patchStudent.Major;
            }
            if (patchStudent.GPA != 0)
            {
                if (patchStudent.GPA < 0 || patchStudent.GPA > 4)
                {
                    return BadRequest("gpa should be between 0 and 4 ");

                }

                student.GPA = patchStudent.GPA;
            }
            await _context.SaveChangesAsync();
            return NoContent();


        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> deleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null || student.IsDeleted)
            {
                return NotFound();
            }
            student.IsDeleted = true;
            await _context.SaveChangesAsync();
            return NoContent();
        }
        
    }
    
    
}

