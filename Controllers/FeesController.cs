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
    public class FeesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _config;

        public FeesController(AppDbContext context, IConfiguration config)
        {
            _context = context;
            _config = config;
        }

        // Add Fee - Only Admin
        [HttpPost, Authorize(Roles = "Admin")]
        public IActionResult AddFee([FromBody] Fee fee)
        {
            if (fee == null || fee.StudentId <= 0)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Invalid fee data",
                    Data = null
                });
            }

            _context.Fees.Add(fee);
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:FeeAdded"] ?? "Fee added successfully",
                Data = new { feeId = fee.Id }
            });
        }

        // Get all fees - Only Admin
        [HttpGet, Authorize(Roles = "Admin")]
        public IActionResult GetAllFees()
        {
            var allFees = _context.Fees.ToList();
            return Ok(new ApiResponse<List<Fee>>
            {
                Success = true,
                Message = "All fee records retrieved successfully",
                Data = allFees
            });
        }

        // Get fee by student - Admin or Student
        [HttpGet("student/{studentId}"), Authorize(Roles = "Admin,Student")]
        public IActionResult GetFeesByStudent(int studentId)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var studentIdClaim = User.FindFirst("StudentId")?.Value;

            // If student is trying to access other student's fees
            if (role != null && role.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrEmpty(studentIdClaim) || studentIdClaim != studentId.ToString())
                {
                    return StatusCode(403, new ApiResponse<object>
                    {
                        Success = false,
                        Message = _config["AppMessages:StudentFeeForbidden"] ?? "You are not authorized to view this fee",
                        Data = null
                    });
                }
            }

            var fees = _context.Fees.Where(f => f.StudentId == studentId).ToList();

            if (!fees.Any())
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:FeeNotFound"] ?? "No fees found for this student",
                    Data = null
                });
            }

            return Ok(new ApiResponse<List<Fee>>
            {
                Success = true,
                Message = _config["AppMessages:FeeRetrieved"] ?? "Fee details retrieved successfully",
                Data = fees
            });
        }

        // Update Fee - Only Admin
        [HttpPut("{id}"), Authorize(Roles = "Admin")]
        public IActionResult UpdateFee(int id, [FromBody] Fee updatedFee)
        {
            var fee = _context.Fees.Find(id);
            if (fee == null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = _config["AppMessages:FeeNotFound"] ?? "Fee not found",
                    Data = null
                });
            }

            fee.PaidAmount = updatedFee.PaidAmount;
            fee.BalanceAmount = updatedFee.BalanceAmount;
            _context.SaveChanges();

            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = _config["AppMessages:FeeUpdated"] ?? "Fee updated successfully",
                Data = null
            });
        }
    }
}
