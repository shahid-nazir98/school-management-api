using Microsoft.AspNetCore.Mvc;
using SchoolApp.API.Models;
using SchoolApp.API.Services;

namespace SchoolApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AttendanceController : ControllerBase
    {
        private readonly AttendanceService _service;

        public AttendanceController(AttendanceService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Mark(Attendance attendance)
        {
            await _service.MarkAttendance(attendance);
           return Ok(new { message = "Attendance Marked" });
        }

        [HttpGet("{studentId}")]
        public async Task<IActionResult> Get(int studentId)
        {
            var data = await _service.GetByStudent(studentId);
            return Ok(data);
        }
    }
}