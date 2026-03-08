using Microsoft.AspNetCore.Mvc;
using api_hexagonal.Interfaces.IServices;
using api_hexagonal.DTO;
using api_hexagonal.Domain;

namespace api_hexagonal.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetStudents()
        {
            List<Student> students = this._service.GetList();
            return Ok(students);
        }

        [HttpGet("{id}")]
        public IActionResult GetStudentById([FromRoute] Guid id)
        {
            Student student = this._service.GetStudentById(id);
            if (student == null) return NotFound();
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateStudentDTO student)
        {
            try
            {
                this._service.CreateStudent(student);
                return Created("", student);
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
         }
    }
}
