using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseHub.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseCode { get; set; } = null!;
        public string CourseTitle { get; set; } = null!;
        public int Sem { get; set; }
        public int Credits { get; set; } = 3;
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
    }
}
