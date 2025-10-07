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
    public class MarksController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public MarksController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Add mark - Only Admin
        [HttpPost, Authorize(Roles = "Admin")]
        public IActionResult AddMark([FromBody] Mark mark)
        {
            if (mark == null)
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:InvalidMark"],
                    Data = null
                });

            _context.Marks.Add(mark);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:MarkAdded"],
                Data = new { markId = mark.Id }
            });
        }

        // Get all marks - Only Admin
        [HttpGet, Authorize(Roles = "Admin")]
        public IActionResult GetAllMarks()
        {
            var allMarks = _context.Marks.ToList();
            return Ok(new ApiResponse<List<Mark>>
            {
                Success = true,
                Message = "All marks retrieved successfully",
                Data = allMarks
            });
        }

        // Get marks by student - Admin or Student
        [HttpGet("student/{studentId}"), Authorize(Roles = "Admin,Student")]
        public IActionResult GetMarksByStudent(int studentId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            if (role != null && role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(studentIdClaim) || studentIdClaim != studentId.ToString())
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = _config["AppMessages:StudentMarkForbidden"],
                        Data = null
                    });
                }
            }

            var marks = _context.Marks.Where(m => m.StudentId == studentId).ToList();
            if (!marks.Any())
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:MarkNotFound"],
                    Data = null
                });

            return Ok(new ApiResponse<List<Mark>>
            {
                Success = true,
                Message = _config["AppMessages:MarkRetrieved"] ?? "Marks retrieved successfully",
                Data = marks
            });
        }
    }
}
