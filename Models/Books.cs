using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    public class Books
    {
        [Key]
        public int BookId { get; set; }
        public string Dept { get; set; }
        public string BookName { get; set; }
        public string Author { get; set; }
        public int PublishYear { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }
    }
}