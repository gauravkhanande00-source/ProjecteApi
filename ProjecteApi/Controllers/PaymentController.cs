using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProjecteApi.Models;

namespace ProjecteApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly CompanyDbContext _context;

        public PaymentController(CompanyDbContext context)
        {
            _context = context;
        }

        // ही मेथड [HttpPost] असणे अनिवार्य आहे
        [HttpPost("ProcessPayment")]
        public async Task<IActionResult> ProcessPayment([FromBody] Payment payment)
        {
            if (payment == null) return BadRequest("डेटा रिक्त आहे.");

            try
            {
                // डेटाबेसमध्ये सेव्ह करा
                _context.EmployeePayments.Add(payment);
                await _context.SaveChangesAsync();

                return Ok(new { message = "Payment saved successfully!" });
            }
            catch (Exception ex)
            {
                // एरर कळण्यासाठी हे खूप महत्त्वाचे आहे
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // इतर मेथड्स (GetByEmployee, Update, Delete) तशाच ठेवा...
    }
}