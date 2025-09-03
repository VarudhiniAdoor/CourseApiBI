using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseApiBI.Models
{
    public class RequestForm
    {
        [Key]
        public int RequestFormId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public DateTime UploadedOn { get; set; } = DateTime.Now;

        // Foreign Key
        public int LearnerId { get; set; }
        [ForeignKey("LearnerId")]
        public Learner Learner { get; set; } = default!;
    }
}
