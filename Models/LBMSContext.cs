using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    public class LBMSContext : DbContext
    {
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Books> Books { get; set; }
        public DbSet<IssueBook> IssueBooks { get; set; }
    }
}