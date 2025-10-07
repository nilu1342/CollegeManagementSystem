using System.Security.Claims;
using CollegeManagementAPI3.Data;
using CollegeManagementAPI3.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;

namespace CollegeManagementAPI3.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public StudentsController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // GET: api/v1/Students
        [HttpGet, Authorize(Roles = "Admin,Student")]
        public IActionResult GetStudents()
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == "StudentId")?.Value;

            if (userRole == "Admin")
            {
                var students = _context.Students.ToList();
                return Ok(new ApiResponse<List<Student>>
                {
                    Success = true,
                    Message = _config["AppMessages:StudentsRetrieved"] ?? "Students retrieved successfully",
                    Data = students
                });
            }
            else if (userRole == "Student" && studentIdClaim != null)
            {
                int studentId = int.Parse(studentIdClaim);
                var student = _context.Students.Where(s => s.Id == studentId).ToList();

                return Ok(new ApiResponse<List<Student>>
                {
                    Success = true,
                    Message = _config["AppMessages:StudentRetrieved"] ?? "Student retrieved successfully",
                    Data = student
                });
            }

            return Forbid();
        }

        // GET: api/v1/Students/{id}
        [HttpGet("{id}"), Authorize(Roles = "Admin,Student")]
        public IActionResult GetStudent(int id)
        {
            var userRole = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            var studentIdClaim = User.Claims.FirstOrDefault(c => c.Type == "StudentId")?.Value;

            // Students can only access their own record
            if (userRole == "Student" && studentIdClaim != null)
            {
                int studentId = int.Parse(studentIdClaim);
                if (studentId != id)
                    return Forbid();
            }

            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:StudentNotFound"],
                    Data = null
                });

            return Ok(new ApiResponse<Student>
            {
                Success = true,
                Message = _config["AppMessages:StudentRetrieved"] ?? "Student retrieved successfully",
                Data = student
            });
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public IActionResult AddStudent([FromBody] Student student)
        {
            if (student == null || string.IsNullOrWhiteSpace(student.Name))
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:StudentNameRequired"],
                    Data = null
                });

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:StudentAdded"],
                Data = new { studentId = student.Id }
            });
        }

        [HttpPut("{id}"), Authorize(Roles = "Admin")]
        public IActionResult UpdateStudent(int id, [FromBody] Student updated)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:StudentNotFound"],
                    Data = null
                });

            student.Name = updated.Name ?? student.Name;
            student.RollNo = updated.RollNo ?? student.RollNo;
            student.Department = updated.Department ?? student.Department;

            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:StudentUpdated"],
                Data = new { studentId = student.Id }
            });
        }

        [HttpDelete("{id}"), Authorize(Roles = "Admin")]
        public IActionResult DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:StudentNotFound"],
                    Data = null
                });

            _context.Students.Remove(student);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:StudentDeleted"],
                Data = null
            });
        }
    }
}
