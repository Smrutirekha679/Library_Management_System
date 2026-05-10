using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    public class IssueBook
    {
        [Key]
        public int IssueId { get; set; }
        public string Dept { get; set; }
        public string Roll_No { get; set; }
        public string Stu_Name { get; set; }
        public string Semester { get; set; }
        public int BookId { get; set; }
        public string BookName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public DateTime DueDate { get; set; }
        public string Status { get; set; }  
    }
}