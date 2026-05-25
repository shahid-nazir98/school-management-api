using Microsoft.AspNetCore.Mvc;
using SchoolApp.API.Models;
using SchoolApp.API.Services;

namespace SchoolApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeeController : ControllerBase
    {
        private readonly FeeService _service;

        public FeeController(FeeService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Add(Fee fee)
        {
            await _service.AddFee(fee);
            return Ok(new { message = "Fee Added" });
        }

        [HttpGet("{studentId}")]
        public async Task<IActionResult> Get(int studentId)
        {
            var data = await _service.GetByStudent(studentId);
            return Ok(data);
        }
       [HttpGet("all")]
public async Task<IActionResult> GetAll()
{
    var data = await _service.GetAllStudentFees();
    return Ok(data);
}

    }
}