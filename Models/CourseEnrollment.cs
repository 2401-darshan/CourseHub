using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseHub.Models;

public class CourseEnrollment
{
    public int EnrollmentId { get; set; }
    public int CourseId { get; set; }
    public int StudentId { get; set; }
    public int AcademicYearId { get; set; }
    public DateTime EnrolledAt { get; set; }
    public bool IsDeleted { get; set; }
}