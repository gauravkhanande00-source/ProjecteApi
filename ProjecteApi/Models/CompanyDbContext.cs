using Microsoft.EntityFrameworkCore;

namespace ProjecteApi.Models
{
    public class CompanyDbContext : DbContext
    {
        public CompanyDbContext(
            DbContextOptions<CompanyDbContext> options)
            : base(options)
        {
        }

        // =========================================
        // EMPLOYEE TABLE
        // =========================================

        public DbSet<Employee> Employees
        {
            get;
            set;
        }

        // =========================================
        // PAYMENT TABLE
        // =========================================

        public DbSet<Payment> EmployeePayments
        {
            get;
            set;
        }

        // =========================================
        // LEAVE REQUEST TABLE
        // =========================================

        public DbSet<EmployeeLeaveRequest>
            EmployeeLeaveRequests
        {
            get;
            set;
        }

        // =========================================
        // LEAVE BALANCE TABLE
        // =========================================

        public DbSet<EmployeeLeaveBalance>
            EmployeeLeaveBalances
        {
            get;
            set;
        }

        // =========================================
        // TABLE MAPPING
        // =========================================

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // EMPLOYEE TABLE
            modelBuilder.Entity<Employee>()
                .ToTable("Employee");

            // PAYMENT TABLE
            modelBuilder.Entity<Payment>()
                .ToTable("EmployeePayments");

            // LEAVE REQUEST TABLE
            modelBuilder.Entity<EmployeeLeaveRequest>()
                .ToTable("EmployeeLeaveRequests");

            // LEAVE BALANCE TABLE
            modelBuilder.Entity<EmployeeLeaveBalance>()
                .ToTable("EmployeeLeaveBalances");
        }
    }
}