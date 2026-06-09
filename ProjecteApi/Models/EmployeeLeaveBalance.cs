using System.ComponentModel.DataAnnotations;

namespace ProjecteApi.Models
{
    public class EmployeeLeaveBalance
    {
        [Key]
        public int BalanceID { get; set; }

        public int EmpID { get; set; }

        public string LeaveType { get; set; }
            = string.Empty;

        // TOTAL LEAVES
        public int TotalLeaves { get; set; }

        // USED LEAVES
        public int UsedLeaves { get; set; }

        // REMAINING LEAVES
        public int RemainingLeaves { get; set; }
    }
}