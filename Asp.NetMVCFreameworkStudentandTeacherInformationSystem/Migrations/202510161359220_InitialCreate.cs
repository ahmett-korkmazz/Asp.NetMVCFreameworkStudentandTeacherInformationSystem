namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.managers",
                c => new
                    {
                        managerID = c.Int(nullable: false, identity: true),
                        managerName = c.String(),
                        managerSurname = c.String(),
                        managerEmail = c.String(),
                        managerUsername = c.String(),
                        managerPassword = c.String(),
                    })
                .PrimaryKey(t => t.managerID);
            
            CreateTable(
                "dbo.Students",
                c => new
                    {
                        StudentID = c.Int(nullable: false, identity: true),
                        StudentName = c.String(nullable: false),
                        StudentSurname = c.String(nullable: false),
                        StudentEmail = c.String(nullable: false),
                        StudentUsername = c.String(nullable: false),
                        StudentPassword = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.StudentID);
            
            CreateTable(
                "dbo.Teachers",
                c => new
                    {
                        TeacherID = c.Int(nullable: false, identity: true),
                        TeacherName = c.String(nullable: false),
                        TeacherSurname = c.String(nullable: false),
                        TeacherEmail = c.String(nullable: false),
                        TeacherUsername = c.String(nullable: false),
                        TeacherPassword = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.TeacherID);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Teachers");
            DropTable("dbo.Students");
            DropTable("dbo.managers");
        }
    }
}
