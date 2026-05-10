namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddPrimaryKey : DbMigration
    {
        public override void Up()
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
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ReturnBooks");
        }
    }
}
