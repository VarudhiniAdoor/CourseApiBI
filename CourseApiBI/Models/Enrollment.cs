using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApiBI.Models
{
    public class Enrollment
    {
        [Key]
        public int EnrollmentId { get; set; }

        // Foreign Keys
        public int LearnerId { get; set; }
        [ForeignKey("LearnerId")]
        public Learner Learner { get; set; } = default!;

        public int CourseId { get; set; }
        [ForeignKey("CourseId")]
        public Course Course { get; set; } = default!;

        public int BatchId { get; set; }
        [ForeignKey("BatchId")]
        public Batch Batch { get; set; } = default!;

        public DateTime EnrollmentDate { get; set; } = DateTime.Now;
    }
}
