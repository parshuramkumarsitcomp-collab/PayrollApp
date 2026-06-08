using Microsoft.AspNetCore.Mvc;
using PayrollAPI.Models;
using PayrollAPI.Services;

namespace PayrollAPI.Controllers
{
    [ApiController]
    [Route("api/payroll")]
    public class PayrollController : ControllerBase
    {
        private readonly PayrollService _service;

        public PayrollController(PayrollService service)
        {
            _service = service;
        }

        // POST /api/payroll/run
        [HttpPost("run")]
        public async Task<IActionResult> RunPayroll([FromBody] PayrollRunRequest request)
        {
            if (request.Month < 1 || request.Month > 12 || request.Year < 2000)
                return BadRequest("Invalid month or year.");

            // Bonus: 409 Conflict if already exists
            if (await _service.PayrollAlreadyExistsAsync(request.Month, request.Year))
                return Conflict("Payroll already finalized for this month/year.");

            var summary = await _service.RunPayrollAsync(request.Month, request.Year);
            return Created($"/api/payroll/{request.Month}/{request.Year}", summary);
        }

        // GET /api/payroll/{month}/{year}
        [HttpGet("{month}/{year}")]
        public async Task<IActionResult> GetPayroll(int month, int year)
        {
            var summary = await _service.GetPayrollAsync(month, year);
            if (summary == null) return NotFound("No payroll found for this month/year.");
            return Ok(summary);
        }

        // GET /api/payroll/{runId}/slip/{employeeId}
        [HttpGet("{runId}/slip/{employeeId}")]
        public async Task<IActionResult> GetSlip(int runId, int employeeId)
        {
            var slip = await _service.GetSlipAsync(runId, employeeId);
            if (slip == null) return NotFound("Payslip not found.");
            return Ok(slip);
        }
    }
}
