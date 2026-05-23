using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjecteApi.Models
{
    // Ha model 'EmployeePayments' table shi link asel
    public class Payment
    {
        [Key]
        public int PaymentID { get; set; } // Primary Key (PK)

        [Required]
        public int EmpID { get; set; } // Foreign Key (FK)

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; } //

        public DateTime PaymentDate { get; set; } = DateTime.Now;

        [Required]
        public string PayMode { get; set; } //

        public string? Remark { get; set; } //
    }
}
