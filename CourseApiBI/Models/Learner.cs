using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApiBI.Models
{
    public class Learner
    {
        [Key]
        public int LearnerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // Foreign Key
        public int DeptId { get; set; }
        [ForeignKey("DeptId")]
        public Department Department { get; set; } = default!;

        // Navigation
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
        public ICollection<RequestForm> RequestForms { get; set; } = new List<RequestForm>();
    }
}
