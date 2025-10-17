namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate4 : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Students", "StudentClass", c => c.String());
            AlterColumn("dbo.Students", "StudentSurname", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Students", "StudentSurname", c => c.String());
            AlterColumn("dbo.Students", "StudentClass", c => c.String(nullable: false));
        }
    }
}
