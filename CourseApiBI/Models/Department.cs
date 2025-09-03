using System.ComponentModel.DataAnnotations;

namespace CourseApiBI.Models
{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        // Navigation
        public ICollection<Learner> Learners { get; set; } = new List<Learner>();
    }
}
