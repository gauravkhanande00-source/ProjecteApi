using Microsoft.EntityFrameworkCore;

namespace ProjecteApi.Models
{
    public class CompanyDbContext : DbContext
    {
        public CompanyDbContext(DbContextOptions<CompanyDbContext> options) : base(options)
        {
        }

        // 1. Employees sathi DbSet
        public DbSet<Employee> Employees { get; set; }

        // 2. NAVIN: Payments sathi DbSet (Navin table link kela)
        public DbSet<Payment> EmployeePayments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Employee class la "Employee" table shi map kela
            modelBuilder.Entity<Employee>().ToTable("Employee");

            // Payment class la "EmployeePayments" table shi map kela
            modelBuilder.Entity<Payment>().ToTable("EmployeePayments");
        }
    }
}
