
using CourseApiBI.Context;
using CourseApiBI.Models;
using Microsoft.AspNetCore.Mvc;

namespace CourseApiBI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LearnerController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public LearnerController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpPost]
        public IActionResult AddLearner(Learner learner)
        {
            _context.Learners.Add(learner);
            _context.SaveChanges();
            return Ok(learner);
        }

        [HttpPost("UploadRequestForm/{learnerId}")]
        public async Task<IActionResult> UploadRequestForm(int learnerId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            string folder = Path.Combine(_env.ContentRootPath, "RequestsFolder");
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            string filePath = Path.Combine(folder, file.FileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var requestForm = new RequestForm
            {
                LearnerId = learnerId,
                FileName = file.FileName,
                FilePath = filePath,
                UploadedOn = DateTime.Now
            };

            _context.RequestForms.Add(requestForm);
            _context.SaveChanges();

            return Ok(requestForm);
        }
    }
}
