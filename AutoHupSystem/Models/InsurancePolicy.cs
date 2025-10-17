using System.ComponentModel.DataAnnotations;

namespace AutoHupSystem.Models
{
    public class InsurancePolicy
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string PolicyNumber { get; set; } = string.Empty;
        public int CoverageAmount { get; set; }
        public int CustomerId { get; set; }

        public Customer? Customer { get; set; }
    }
}
