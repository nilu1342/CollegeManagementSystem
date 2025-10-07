using System.ComponentModel.DataAnnotations;

namespace CollegeManagementAPI3.Models
{
    public class Fee
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public decimal PaidAmount { get; set; }

        [Required]
        public decimal BalanceAmount { get; set; }
    }
}
