using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjecteApi.Models;

namespace ProjecteApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly CompanyDbContext _db;

        public EmployeeController(CompanyDbContext db)
        {
            _db = db;
        }

        // =========================================
        // GET ALL EMPLOYEES
        // =========================================
        [HttpGet]
        public async Task<ActionResult> GetEmployees()
        {
            return Ok(await _db.Employees.ToListAsync());
        }

        // =========================================
        // GET EMPLOYEE BY ID
        // =========================================
        [HttpGet("{id}")]
        public async Task<ActionResult<Employee>> GetEmployeeById(int id)
        {
            var employee = await _db.Employees.FindAsync(id);

            if (employee == null)
                return NotFound();

            return Ok(employee);
        }

        // =========================================
        // CREATE EMPLOYEE
        // =========================================
        [HttpPost]
        public async Task<ActionResult<Employee>> CreateEmployee(
            [FromBody] Employee emp)
        {
            await _db.Employees.AddAsync(emp);

            await _db.SaveChangesAsync();

            return Ok(emp);
        }

        // =========================================
        // UPDATE EMPLOYEE
        // =========================================
        [HttpPut("{Id}")]
        public async Task<ActionResult<Employee>> UpdateEmployee(
            int Id,
            [FromBody] Employee emp)
        {
            if (Id != emp.empid)
                return BadRequest("ID mismatch");

            var existingEmp =
                await _db.Employees.FindAsync(Id);

            if (existingEmp == null)
                return NotFound("Employee not found");

            existingEmp.empname = emp.empname;
            existingEmp.empdesignation = emp.empdesignation;
            existingEmp.empmobile = emp.empmobile;
            existingEmp.empemail = emp.empemail;
            existingEmp.empsalary = emp.empsalary;

            if (!string.IsNullOrEmpty(emp.photopath))
            {
                existingEmp.photopath = emp.photopath;
            }

            await _db.SaveChangesAsync();

            return Ok(existingEmp);
        }

        // =========================================
        // DELETE EMPLOYEE
        // =========================================
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Deleteemp(int Id)
        {
            var emp =
                await _db.Employees.FindAsync(Id);

            if (emp == null)
                return NotFound();

            _db.Employees.Remove(emp);

            await _db.SaveChangesAsync();

            return Ok();
        }

        // =========================================
        // PROCESS PAYMENT
        // =========================================
        [HttpPost("process-payment")]
        [IgnoreAntiforgeryToken]
        public async Task<ActionResult> ProcessPayment(
            [FromBody] Payment payment)
        {
            try
            {
                if (payment == null)
                {
                    return BadRequest(
                        new
                        {
                            message = "Data is null"
                        });
                }

                bool employeeExists =
                    await _db.Employees.AnyAsync(
                        e => e.empid == payment.EmpID);

                if (!employeeExists)
                {
                    return BadRequest(
                        new
                        {
                            message = "Invalid Employee ID"
                        });
                }

                payment.PaymentDate =
                    payment.PaymentDate == default
                    ? DateTime.Now
                    : payment.PaymentDate;

                await _db.EmployeePayments.AddAsync(payment);

                await _db.SaveChangesAsync();

                return Ok(
                    new
                    {
                        message =
                            "Payment Saved Successfully"
                    });
            }
            catch (Exception ex)
            {
                return StatusCode(
                    500,
                    new
                    {
                        message = ex.Message
                    });
            }
        }

        // =========================================
        // 🔥 GET ALL PAYMENTS FOR GRAPH
        // =========================================
        [HttpGet("all-payments")]
        public async Task<IActionResult> GetAllPayments()
        {
            var payments =
                await _db.EmployeePayments.ToListAsync();

            return Ok(payments);
        }

        // =========================================
        // PAYMENT HISTORY
        // =========================================
        [HttpGet("payment-history/{id}")]
        public async Task<ActionResult> GetPaymentHistory(int id)
        {
            var history =
                await _db.EmployeePayments
                    .Where(p => p.EmpID == id)
                    .OrderByDescending(
                        p => p.PaymentDate)
                    .ToListAsync();

            return Ok(history);
        }

        // =========================================
        // UPDATE PAYMENT
        // =========================================
        [HttpPost("update-inline-payment")]
        public async Task<ActionResult> UpdateInlinePayment(
            [FromBody] Payment payment)
        {
            var existingPayment =
                await _db.EmployeePayments
                    .FirstOrDefaultAsync(
                        x => x.PaymentID
                             == payment.PaymentID);

            if (existingPayment == null)
                return NotFound();

            existingPayment.Amount = payment.Amount;
            existingPayment.PayMode = payment.PayMode;
            existingPayment.Remark = payment.Remark;

            await _db.SaveChangesAsync();

            return Ok(
                new
                {
                    message =
                        "Payment Updated Successfully"
                });
        }

        // =========================================
        // DELETE PAYMENT
        // =========================================
        [HttpDelete("delete-payment/{id}")]
        public async Task<ActionResult> DeletePayment(int id)
        {
            var payment =
                await _db.EmployeePayments.FindAsync(id);

            if (payment == null)
                return NotFound();

            _db.EmployeePayments.Remove(payment);

            await _db.SaveChangesAsync();

            return Ok();
        }

        // =========================================
        // CHECK EMAIL
        // =========================================
        [HttpGet("check-email")]
        public async Task<IActionResult> CheckEmail(
            string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return Ok(
                    new
                    {
                        isExists = false
                    });
            }

            var exists =
                await _db.Employees.AnyAsync(
                    e => e.empemail.ToLower()
                        == email.Trim().ToLower());

            return Ok(
                new
                {
                    isExists = exists
                });
        }

        // =========================================
        // CHECK MOBILE
        // =========================================
        [HttpGet("check-mobile")]
        public async Task<IActionResult> CheckMobile(
            string mobile)
        {
            if (string.IsNullOrEmpty(mobile))
            {
                return Ok(
                    new
                    {
                        isExists = false
                    });
            }

            var exists =
                await _db.Employees.AnyAsync(
                    e => e.empmobile.Trim()
                        == mobile.Trim());

            return Ok(
                new
                {
                    isExists = exists
                });
        }
    }
}