using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Library_Management_System.Controllers
{
    public class StaffController : Controller
    {
        // GET: Staff
        LBMSContext db = new LBMSContext();
        public ActionResult AllBook()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Staff")
            {
                return RedirectToAction("Login", "Login");
            }
            var books = db.Books.ToList();
            return View(books);
        }        
    }
}