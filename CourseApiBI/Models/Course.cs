using System.ComponentModel.DataAnnotations;

namespace CourseApiBI.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }
        public string CourseName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int Duration { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; } = DateTime.Now;
        public int? ModifiedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public bool IsActive { get; set; } = true;

        //public ICollection<Batch> Batches { get; set; } = new List<Batch>();
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}
