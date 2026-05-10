using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Library_Management_System.Models
{
    public class Login
    {
        public string UserType {  get; set; }   
        public string UserName {  get; set; }
        public string Password { get; set; }
    }
}