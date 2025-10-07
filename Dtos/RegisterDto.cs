using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Dtos
{
    public class RegisterDto
    {
        [Required, EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        // optional: "Student" or "Admin"
        public string Role { get; set; } = "Student";

        // optional student info used only when Role == "Student"
        public string? Name { get; set; }      // make nullable
        public string? RollNo { get; set; }    // make nullable
        public string? Department { get; set; } // make nullable
    }
}
