namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddBookIssueTBL : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.IssueBooks",
                c => new
                    {
                        IssueId = c.Int(nullable: false, identity: true),
                        Dept = c.String(),
                        Roll_No = c.String(),
                        Stu_Name = c.String(),
                        Semester = c.String(),
                        BookId = c.Int(nullable: false),
                        BookName = c.String(),
                        IssueDate = c.DateTime(nullable: false),
                        DueDate = c.DateTime(nullable: false),
                        ReturnStatus = c.String(),
                        Status = c.String(),
                    })
                .PrimaryKey(t => t.IssueId);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.IssueBooks");
        }
    }
}
