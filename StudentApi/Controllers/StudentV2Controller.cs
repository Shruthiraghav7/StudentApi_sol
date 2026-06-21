using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.DTO_s;
using StudentApi.Models;
using StudentApi.Repositories;
using System.Data;

namespace StudentApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    [ApiVersion("2.0")]

    public class StudentV2Controller : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentV2Controller(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var res=_context.students.FirstOrDefault();
            var stu = new Student
            {
                Name = res.Name,
                Age = res.Age

            };

            return Ok(stu);
        }
    }
}
