using System.ComponentModel.DataAnnotations;

namespace AutoHupSystem.Models
{
    public class Customer
    {
        [Key]
        public int Id { get; set; }
        [Required]   
        public string Name { get; set; } = string.Empty;
        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;
        [Phone] 
        public string Phone { get; set; } =string.Empty;
        public InsurancePolicy ?InsurancePolicy { get; set; }    
        public List<Car>? cars { get; set; }
    }
}
