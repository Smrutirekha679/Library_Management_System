namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class RemoveReturnStatus : DbMigration
    {
        public override void Up()
        {
            DropColumn("dbo.IssueBooks", "ReturnStatus");
        }
        
        public override void Down()
        {
            AddColumn("dbo.IssueBooks", "ReturnStatus", c => c.String());
        }
    }
}
