
using CourseApiBI.Context;
using CourseApiBI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseApiBI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Enroll(Enrollment enrollment)
        {
            enrollment.EnrollmentDate = DateTime.Now;
            _context.Enrollments.Add(enrollment);
            _context.SaveChanges();
            return Ok(enrollment);
        }
    }
}
