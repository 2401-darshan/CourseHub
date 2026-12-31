using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseHub.Models
{
    public class CourseWiseFaculty
    {
        public int CourseWiseFacultyId { get; set; }
        public int CourseId { get; set; }
        public int FacultyId { get; set; }
        public int AcademicYearId { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
