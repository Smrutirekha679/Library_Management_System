using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    [Table("Student")]
    public class Student
    {
        [Key]
        public int Stu_Id { get; set; }
        public string Dept { get; set; }
        public string Roll_No { get; set; } 
        public string Stu_Name { get; set; }
        public int AdmissionYear { get; set; }
        public string Semester { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }
}