using Microsoft.AspNetCore.Mvc;
using SchoolApp.API.Models;
using SchoolApp.API.Services;

namespace SchoolApp.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _service;

        public StudentController(StudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAll();
            return Ok(data);
        }

        [HttpPost]
        public async Task<IActionResult> Add(Student student)
        {
            await _service.Add(student);
           return Ok(new { message = "Student Added" });
        }

        [HttpPut]
        public async Task<IActionResult> Update(Student student)
        {
            await _service.Update(student);
           return Ok(new { message = "Student Updated" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.Delete(id);
           return Ok(new { message = "Student Deleted" });
        }
    }
}