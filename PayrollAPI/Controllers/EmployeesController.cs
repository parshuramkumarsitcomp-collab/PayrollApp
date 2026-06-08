using Microsoft.AspNetCore.Mvc;
using PayrollAPI.Services;

namespace PayrollAPI.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : ControllerBase
    {
        private readonly PayrollService _service;

        public EmployeesController(PayrollService service)
        {
            _service = service;
        }

        // GET /api/employees
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var employees = await _service.GetAllEmployeesAsync();
            return Ok(employees);
        }
    }
}
