using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTO_s;
using StudentApi.Models;
using StudentApi.Repositories;
using StudentApi.Service;
using System.Data;

namespace StudentApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion("1.0")]

    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _studentRepository;
        private readonly ILogger<StudentController> _logger;

        private readonly AppDbContext  _context;

        private readonly IWeatherService _weatherService;

        public StudentController(IStudentRepository studentRepository,ILogger<StudentController> logger, AppDbContext context,
            IWeatherService weatherService)
        {
            _context = context;
            _weatherService = weatherService;
            _studentRepository = studentRepository;
            _logger = logger;
        }

        [Authorize(Roles ="User,Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1,int pageSize = 2,string? search = null,string? department = null,string? sortBy = null)
        {
            _logger.LogInformation("Fetching all student info");
            var student = await _studentRepository.GetAllAsync(pageNumber,pageSize,search,department,sortBy);
            if(!student.Any())
            {
                _logger.LogWarning("No student found");
                return NotFound();

            }
            else
            {
                var result = student.Select(s => new CreatestudentDto
                {

                    Name = s.Name,
                    age = s.Age,
                    Department = s.Department,

                });
                return Ok(result);
            }
           
        }

        [Authorize(Roles ="User,Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student =
                await _context.students
                              .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
                return NotFound();

            var weather =
                await _weatherService.GetWeather(student.City);

            var response =
                new StudentDetailsResponse
                {
                    Id = student.Id,
                    Name = student.Name,
                    City = student.City,
                    Temperature = weather.Main.Temp,
                    Humidity = weather.Main.Humidity
                };

            return Ok(response);
        }

        /* public async Task<IActionResult> GetById(int id)
         {

             var student = await _studentRepository.GetByIdAsync(id);
             if (student == null)
                 return NotFound();
             var result = new CreatestudentDto
             {

                 Name = student.Name,
                 age=student.Age,
                 Department= student.Department, 
             };
             return Ok(result);
         }*/


        [Authorize(Roles ="Admin")]
        [HttpPost]
        public async Task<IActionResult> Create(CreatestudentDto dto)
        {
            var student = new Student()
            {
                Name = dto.Name,
                Age = dto.age,
                Department = dto.Department
            };
           await _studentRepository.AddAsync(student);
            await _studentRepository.SaveAsync();
            // return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            if (id != student.Id)
                return BadRequest();
            _studentRepository.Update(student);
            await _studentRepository.SaveAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _studentRepository.GetByIdAsync(id);
            if (student == null)
                return NotFound();
            _studentRepository.Delete(student);
            await _studentRepository.SaveAsync();
            return NoContent();


        }
    }
}
