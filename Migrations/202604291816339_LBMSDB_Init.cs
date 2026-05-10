namespace Library_Management_System.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class LBMSDB_Init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Admins",
                c => new
                    {
                        AdminId = c.Int(nullable: false, identity: true),
                        Name = c.String(),
                        PhoneNo = c.Long(nullable: false),
                        Email = c.String(),
                        Password = c.String(),
                    })
                .PrimaryKey(t => t.AdminId);
            
            CreateTable(
                "dbo.Books",
                c => new
                    {
                        BookId = c.Int(nullable: false, identity: true),
                        Dept = c.String(),
                        BookName = c.String(),
                        Author = c.String(),
                        PublishYear = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Price = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.BookId);
            
            CreateTable(
                "dbo.Staffs",
                c => new
                    {
                        StaffId = c.Int(nullable: false, identity: true),
                        Dept = c.String(),
                        StaffName = c.String(),
                        Address = c.String(),
                        Contact = c.Long(nullable: false),
                        Email = c.String(),
                        Password = c.String(),
                    })
                .PrimaryKey(t => t.StaffId);
            
            CreateTable(
                "dbo.Student",
                c => new
                    {
                        Stu_Id = c.Int(nullable: false, identity: true),
                        Dept = c.String(),
                        Roll_No = c.String(),
                        Stu_Name = c.String(),
                        AdmissionYear = c.Int(nullable: false),
                        Semester = c.String(),
                        Email = c.String(),
                        Password = c.String(),
                    })
                .PrimaryKey(t => t.Stu_Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.Student");
            DropTable("dbo.Staffs");
            DropTable("dbo.Books");
            DropTable("dbo.Admins");
        }
    }
}
