namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class DeleteReturnBook : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.IssueBooks", "ReturnDate", c => c.DateTime(nullable: false));
            DropTable("dbo.ReturnBooks");
        }
        
        public override void Down()
        {
            CreateTable(
                "dbo.ReturnBooks",
                c => new
                    {
                        ReturnID = c.Int(nullable: false, identity: true),
                        Dept = c.String(),
                        Roll_No = c.Int(nullable: false),
                        ReturnDate = c.DateTime(nullable: false),
                        Status = c.String(),
                        Fine = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.ReturnID);
            
            DropColumn("dbo.IssueBooks", "ReturnDate");
        }
    }
}
