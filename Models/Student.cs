using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Models
{
    public class Student
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = null!;

        [Required]
        public string RollNo { get; set; } = null!;

        [Required]
        public string Department { get; set; } = null!;
    }
}
