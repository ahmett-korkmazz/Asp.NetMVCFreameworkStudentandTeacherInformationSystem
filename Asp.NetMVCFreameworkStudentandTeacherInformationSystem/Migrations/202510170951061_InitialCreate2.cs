namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate2 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Teachers", "Teacherbranch", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Teachers", "Teacherbranch");
        }
    }
}
