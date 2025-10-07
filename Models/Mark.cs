using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Models
{
    public class Mark
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public int Score { get; set; }
    }
}
