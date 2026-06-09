using System.ComponentModel.DataAnnotations;

namespace ProjecteApi.Models
{
    public class EmployeeLeaveRequest
    {
        [Key]
        public int RequestID { get; set; }

        public int EmpID { get; set; }

        public string LeaveType { get; set; }
            = string.Empty;

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public int TotalDays { get; set; }

        public string? Reason { get; set; }

        public string Status { get; set; }
            = "Pending";

        public DateTime AppliedDate
        {
            get;
            set;
        } = DateTime.Now;

        public string? AdminRemark
        {
            get;
            set;
        }
        public bool IsRead { get; set; } = false;
    }
}
