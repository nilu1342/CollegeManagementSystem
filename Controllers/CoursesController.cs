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
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;
        public CoursesController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        [HttpGet, Authorize(Roles = "Admin,Student")]
        public IActionResult GetAllCourses()
        {
            var courses = _context.Courses.ToList();
            if (!courses.Any())
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:CourseNotFound"],
                    Data = null
                });

            return Ok(new ApiResponse<List<Course>>
            {
                Success = true,
                Message = _config["AppMessages:CoursesRetrieved"] ?? "Courses retrieved successfully",
                Data = courses
            });
        }

        [HttpGet("{id}"), Authorize(Roles = "Admin,Student")]
        public IActionResult GetCourseById(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:CourseNotFound"],
                    Data = null
                });

            return Ok(new ApiResponse<Course>
            {
                Success = true,
                Message = _config["AppMessages:CoursesRetrieved"] ?? "Course retrieved successfully",
                Data = course
            });
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public IActionResult AddCourse([FromBody] Course course)
        {
            if (course == null || string.IsNullOrWhiteSpace(course.Name))
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:CourseNameRequired"] ?? "Course name is required",
                    Data = null
                });

            course.Description = string.IsNullOrEmpty(course.Description)
                ? _config["Defaults:CourseDescription"]
                : course.Description;

            _context.Courses.Add(course);
            _context.SaveChanges();

            return CreatedAtAction(nameof(GetCourseById), new { id = course.Id, version = "1.0" },
                new ApiResponse<object>
                {
                    Success = true,
                    Message = _config["AppMessages:CourseAdded"],
                    Data = new { courseId = course.Id }
                });
        }

        [HttpPut("{id}"), Authorize(Roles = "Admin")]
        public IActionResult UpdateCourse(int id, [FromBody] Course updatedCourse)
        {
            if (updatedCourse == null)
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:InvalidRequest"] ?? "Invalid request data",
                    Data = null
                });

            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:CourseNotFound"],
                    Data = null
                });

            course.Name = !string.IsNullOrWhiteSpace(updatedCourse.Name) ? updatedCourse.Name : course.Name;
            course.Description = !string.IsNullOrWhiteSpace(updatedCourse.Description) ? updatedCourse.Description : course.Description;

            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:CourseUpdated"],
                Data = new { courseId = course.Id }
            });
        }

        [HttpDelete("{id}"), Authorize(Roles = "Admin")]
        public IActionResult DeleteCourse(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course == null)
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:CourseNotFound"],
                    Data = null
                });

            _context.Courses.Remove(course);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:CourseDeleted"],
                Data = null
            });
        }
    }
}
