namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models.TeachingContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models.TeachingContext";
        }

        protected override void Seed(Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models.TeachingContext context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
