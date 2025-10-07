using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        // store hashed password here
        public string PasswordHash { get; set; }

        // optional: "Admin" or "Student"
        public string Role { get; set; }

        // optional link to Student record
        public int? StudentId { get; set; }
    }
}
