using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Models
{
    public class Course
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        public string? Description { get; set; }
    }
}
