using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Library_Management_System.Controllers
{
    public class StudentController : Controller
    {
        // GET: Student
        LBMSContext db = new LBMSContext();

        public ActionResult IssueHistory()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Login");
            }
            int uid= Convert.ToInt32(Session["UserId"]);
            string rollNo = db.Students.Where(s => s.Stu_Id == uid).FirstOrDefault().Roll_No;
            var data = db.IssueBooks.Where(x => x.Roll_No == rollNo).ToList();
            return View(data);
        }
        public ActionResult AllBook()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Student")
            {
                return RedirectToAction("Login", "Login");
            }
            int uid = Convert.ToInt32(Session["UserId"]);
            string dept= db.Students.Where(s => s.Stu_Id == uid).FirstOrDefault().Dept;
            var books = db.Books.Where(x => x.Dept == dept).ToList();
            return View(books);
        }
    }
}