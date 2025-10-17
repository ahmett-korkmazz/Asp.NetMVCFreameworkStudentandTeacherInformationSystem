using System.Data.Entity;
namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models
{
    public class TeachingContext : DbContext
    {
        public TeachingContext() : base("name=TeachingContext") { }
        public virtual DbSet<Student> Students { get; set; }

        public virtual DbSet<Teacher> Teachers { get; set; }
        public virtual DbSet<manager> Managers { get; set; }

    }
}