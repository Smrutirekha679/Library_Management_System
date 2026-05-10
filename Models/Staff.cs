using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    public class Staff
    {
        [Key]
        public int StaffId { get; set; }
        public string Dept { get; set; }
        public string StaffName { get; set; }
        public string Address { get; set; }
        public long Contact { get; set; }
        public string Email  { get; set; }
        public string Password { get; set; }

    }
}