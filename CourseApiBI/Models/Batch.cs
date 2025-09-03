using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApiBI.Models
{
    public class Batch
    {
        [Key]
        public int BatchId { get; set; }
        public string BatchName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Foreign Key
        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = default!;

        // Navigation
        public ICollection<Enrollment> Enrollments { get; set; }= new List<Enrollment>();
    }
}
