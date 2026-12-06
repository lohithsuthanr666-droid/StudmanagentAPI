using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    // "static" means this list is shared by all requests.
    // Data is stored in memory only, so it RESETS when the app restarts.
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Arjun Kumar", Email = "arjun@example.com", Age = 18, Course = "Computer Science" },
        new Student { Id = 2, Name = "Meera Nair", Email = "meera@example.com", Age = 19, Course = "Electronics" }
    };

    // The next Id to give to a new student.
    private static int _nextId = 3;

    // GET: api/students
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<List<Student>> GetAllStudents()
    {
        return Ok(_students); // 200 OK
    }

    // GET: api/students/1
    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Student> GetStudentById(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound(); // 404 Not Found
        }

        return Ok(student); // 200 OK
    }

    // POST: api/students
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<Student> CreateStudent(Student student)
    {
        // [ApiController] automatically checks the validation attributes.
        // If the data is invalid, it returns 400 Bad Request by itself.

        student.Id = _nextId;
        _nextId++;
        _students.Add(student);

        // 201 Created, with a Location header pointing to the new student.
        return CreatedAtAction(nameof(GetStudentById), new { id = student.Id }, student);
    }

    // PUT: api/students/1
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateStudent(int id, Student updatedStudent)
    {
        var existingStudent = _students.FirstOrDefault(s => s.Id == id);

        if (existingStudent == null)
        {
            return NotFound(); // 404 Not Found
        }

        // The Id comes from the URL, so any Id in the body is ignored.
        existingStudent.Name = updatedStudent.Name;
        existingStudent.Email = updatedStudent.Email;
        existingStudent.Age = updatedStudent.Age;
        existingStudent.Course = updatedStudent.Course;

        return NoContent(); // 204 No Content
    }

    // DELETE: api/students/1
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteStudent(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student == null)
        {
            return NotFound(); // 404 Not Found
        }

        _students.Remove(student);

        return NoContent(); // 204 No Content
    }
}
