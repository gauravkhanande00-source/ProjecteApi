using System.ComponentModel.DataAnnotations;

namespace ProjecteApi.Models
{
    public class Employee
    {
        [Key]
        public int empid { get; set; }

        public string empname { get; set; } = string.Empty;

        public string empmobile { get; set; } = string.Empty;

        public string empemail { get; set; } = string.Empty;

        // ✅ PASSWORD ADDED
        [Required]
        public string emppassword { get; set; } = string.Empty;

        public string empdesignation { get; set; } = string.Empty;

        public decimal empsalary { get; set; }

        public string? photopath { get; set; }
    }
}