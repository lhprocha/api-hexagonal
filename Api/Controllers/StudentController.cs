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

        [HttpGet]
        public IActionResult GetStudentById([FromQuery] int Id)
        {
            Student student = this._service.GetStudentById(Id);
            return Ok(student);
        }

        [HttpPost]
        public IActionResult Create([FromBody] CreateStudentDTO student)
        {
            try
            {
                this._service.CreateStudent(student);
                return Created();
            }
            catch (Exception ex) {
                return BadRequest(ex.Message);
            }
         }
    }
}
