namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate3 : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Students", "StudentClass", c => c.String(nullable: false));
            AlterColumn("dbo.Students", "StudentSurname", c => c.String());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "StudentSurname", c => c.String(nullable: false));
            DropColumn("dbo.Students", "StudentClass");
        }
    }
}
