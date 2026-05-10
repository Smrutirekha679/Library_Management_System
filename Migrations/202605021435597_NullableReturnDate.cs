namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class NullableReturnDate : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.IssueBooks", "ReturnDate", c => c.DateTime());
        }
        
        public override void Down()
        {
            AlterColumn("dbo.IssueBooks", "ReturnDate", c => c.DateTime(nullable: false));
        }
    }
}
