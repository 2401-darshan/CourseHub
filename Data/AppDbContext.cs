using Microsoft.EntityFrameworkCore;
using CourseHub.Models;

namespace CourseHub.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) 
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AcademicYear> AcademicYears { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseWiseFaculty> CourseWiseFaculties { get; set; }
        public DbSet<CourseEnrollment> CourseEnrollments { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Submission> Submissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Users
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            // Courses
            modelBuilder.Entity<Course>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.CreatedBy);
            
            modelBuilder.Entity<Course>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(c => c.UpdatedBy);

            // CourseWiseFaculty
            modelBuilder.Entity<CourseWiseFaculty>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(w => w.CourseId);
            
            modelBuilder.Entity<CourseWiseFaculty>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(w => w.FacultyId);
            
            modelBuilder.Entity<CourseWiseFaculty>()
                .HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(w => w.AcademicYearId);

            // CourseEnrollments
            modelBuilder.Entity<CourseEnrollment>()
                .HasKey(e => e.EnrollmentId);

            modelBuilder.Entity<CourseEnrollment>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(e => e.CourseId);

            modelBuilder.Entity<CourseEnrollment>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(e => e.StudentId);

            modelBuilder.Entity<CourseEnrollment>()
                .HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(e => e.AcademicYearId);

            // Assignments
            modelBuilder.Entity<Assignment>()
                .HasOne<Course>()
                .WithMany()
                .HasForeignKey(a => a.CourseId);
            
            modelBuilder.Entity<Assignment>()
                .HasOne<AcademicYear>()
                .WithMany()
                .HasForeignKey(a => a.AcademicYearId);
            
            modelBuilder.Entity<Assignment>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(a => a.CreatedBy);
            
            modelBuilder.Entity<Assignment>()
                .HasOne<User>() 
                .WithMany()
                .HasForeignKey(a => a.UpdatedBy);

            // Submissions
            modelBuilder.Entity<Submission>()
                .HasOne<Assignment>()
                .WithMany()
                .HasForeignKey(s => s.AssignmentId);
            
            modelBuilder.Entity<Submission>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.StudentId);
            
            modelBuilder.Entity<Submission>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(s => s.GradedBy);

            //Unique index
            modelBuilder.Entity<Role>().HasIndex(r => r.RoleName).IsUnique();
            modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
            modelBuilder.Entity<AcademicYear>().HasIndex(a => a.AcademicYearName).IsUnique();
            modelBuilder.Entity<Course>().HasIndex(c => c.CourseCode).IsUnique();
            
            // ------------

            //Default values
            //user
            modelBuilder.Entity<User>().Property(u => u.IsActive).HasDefaultValue(true);
            modelBuilder.Entity<User>().Property(u => u.IsDeleted).HasDefaultValue(false);
            modelBuilder.Entity<User>().Property(u => u.CreatedAt).HasDefaultValue("GETUTCDATE()");

            //AcademicYear
            modelBuilder.Entity<AcademicYear>().Property(a => a.IsActive).HasDefaultValue(true);
            modelBuilder.Entity<AcademicYear>().Property(a => a.IsDeleted).HasDefaultValue(false)
            modelBuilder.Entity<AcademicYear>().Property(a => a.CreatedAt).HasDefaultValue("GETUTCDATE()");

            //Courses
            modelBuilder.Entity<Course>().Property(c => c.Credits).HasDefaultValue(3);
            modelBuilder.Entity<Course>().Property(c => c.IsDeleted).HasDefaultValue(false);
            modelBuilder.Entity<Course>().Property(c => c.CreatedAt).HasDefaultValue("GETUTCDATE()");

            //CourseWiseFaculty
            modelBuilder.Entity<CourseWiseFaculty>().Property(w => w.IsDeleted).HasDefaultValue(false);
            modelBuilder.Entity<CourseWiseFaculty>().Property(w => w.CreatedAt).HasDefaultValue("GETUTCDATE()");

            //CourseEnrollments
            modelBuilder.Entity<CourseEnrollment>().Property(e => e.EnrolledAt).HasDefaultValue("GETUTCDATE()");
            modelBuilder.Entity<CourseEnrollment>().Property(e => e.IsDeleted).HasDefaultValue(false);

            //Assignments
            modelBuilder.Entity<Assignment>().Property(a => a.MaxMarks).HasDefaultValue(100);
            modelBuilder.Entity<Assignment>().Property(a => a.IsDeleted).HasDefaultValue(false);
            modelBuilder.Entity<Assignment>().Property(a => a.CreatedAt).HasDefaultValue("GETUTCDATE()");

            //Submissions
            modelBuilder.Entity<Submission>().Property(s => s.IsLate).HasDefaultValue(false);
            modelBuilder.Entity<Submission>().Property(s => s.IsDeleted).HasDefaultValue(false);
            modelBuilder.Entity<Submission>().Property(s => s.CreatedAt).HasDefaultValue("GETUTCDATE()");
            modelBuilder.Entity<Submission>().Property(s => s.Status).HasDefaultValue("Pending");
            // ---------------

            //Check constraints
            //Course
            modelBuilder.Entity<Course>().ToTable(c => c.HasCheckConstraint("CK_Courses_Credits","Credits BETWEEN 1 AND 6"));
            modelBuilder.Entity<Course>().ToTable(c => c.HasCheckConstraint("CK_Courses_Sem", "Sem BETWEEN 1 AND 8"));

            //Submissions
            modelBuilder.Entity<Submission>().ToTable(s => s.HasCheckConstraint("CK_Submissions_Status", "Status IN ('Pending', 'Submitted', 'Graded')"));


            // Stop cascade delete
            foreach (var fk in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
                fk.DeleteBehavior = DeleteBehavior.NoAction;
        }
    }
}
