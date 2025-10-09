using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using CollegeManagementAPI3.Data;
using CollegeManagementAPI3.Dtos;
using CollegeManagementAPI3.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace CollegeManagementAPI3.Controllers
{
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly PasswordHasher<User> _passwordHasher;

        public UsersController(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
            _passwordHasher = new PasswordHasher<User>();
        }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.Email) || string.IsNullOrWhiteSpace(dto.Password))
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = _configuration["AppMessages:EmailPasswordRequired"],
                        Data = null
                    });

                if (_context.Users.Any(u => u.Email == dto.Email))
                    return BadRequest(new ApiResponse<object>
                    {
                        Success = false,
                        Message = _configuration["AppMessages:UserAlreadyRegistered"],
                        Data = null
                    });

                var user = new User
                {
                    Email = dto.Email.Trim(),
                    Role = string.IsNullOrWhiteSpace(dto.Role) ? "Student" : dto.Role
                };

                user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

                if (user.Role.Equals("Student", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(dto.Name))
                {
                    var student = new Student
                    {
                        Name = dto.Name,
                        RollNo = dto.RollNo,
                        Department = dto.Department
                    };
                    _context.Students.Add(student);
                    _context.SaveChanges();
                    user.StudentId = student.Id;
                }

                _context.Users.Add(user);
                _context.SaveChanges();

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = _configuration["AppMessages:UserRegistered"],
                    Data = new { userId = user.Id }
                });
            }
            catch (Exception ex)
            {
                // ✅ This will reveal the actual error cause (e.g., DB connection, null values, etc.)
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            try
            {
                var user = _context.Users.FirstOrDefault(u => u.Email == dto.Email);
                if (user == null)
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = _configuration["AppMessages:InvalidCredentials"],
                        Data = null
                    });

                var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
                if (verification == PasswordVerificationResult.Failed)
                    return Unauthorized(new ApiResponse<object>
                    {
                        Success = false,
                        Message = _configuration["AppMessages:InvalidCredentials"],
                        Data = null
                    });

                var jwtSection = _configuration.GetSection("Jwt");
                var key = Encoding.UTF8.GetBytes(jwtSection["Key"]);
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.Role, user.Role ?? "Student")
                };
                if (user.StudentId.HasValue)
                {
                    claims.Add(new Claim("StudentId", user.StudentId.Value.ToString()));
                }

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddMinutes(double.Parse(jwtSection["DurationMinutes"])),
                    Issuer = jwtSection["Issuer"],
                    Audience = jwtSection["Audience"],
                    SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
                };

                var tokenHandler = new JwtSecurityTokenHandler();
                var token = tokenHandler.CreateToken(tokenDescriptor);
                var tokenString = tokenHandler.WriteToken(token);

                return Ok(new ApiResponse<object>
                {
                    Success = true,
                    Message = _configuration["AppMessages:LoginSuccess"],
                    Data = new
                    {
                        token = tokenString,
                        expiresInMinutes = jwtSection["DurationMinutes"],
                        user = new { user.Id, user.Email, user.Role, user.StudentId }
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = ex.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }
    }
}
