using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Library_Management_System.Controllers
{
    public class LoginController : Controller
    {
        LBMSContext db = new LBMSContext();
        // GET: Login
        public ActionResult Login()
        {
            //var data = db.Admins.ToList();
            return View();
        }
        [HttpPost]
        public ActionResult Login(Login user)
        {
            if (user.UserType == "Admin")
            {
                var data = db.Admins.Where(x => x.Email == user.UserName && x.Password == user.Password).FirstOrDefault();
                if (data != null)
                {
                    Session["Usertype"]="Admin";
                    Session["UserId"] = data.AdminId;
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Message = "Invalid Username or Password";
            }
            else if (user.UserType == "Staff")
            {
                var data = db.Staffs.Where(x => x.Email == user.UserName && x.Password == user.Password).FirstOrDefault();
                if (data != null)
                {
                    Session["Usertype"] = "Staff";
                    Session["UserId"] = data.StaffId;
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Message = "Invalid Username or Password";
            }
            else if (user.UserType == "Student")
            {
                var data = db.Students.Where(x => x.Email == user.UserName && x.Password == user.Password).FirstOrDefault();
                if (data != null)
                {
                    Session["Usertype"] = "Student";
                    Session["UserId"] = data.Stu_Id;
                    return RedirectToAction("Index", "Home");
                }
                ViewBag.Message = "Invalid Username or Password";
            }
            return View();
        }
        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }

    }
}