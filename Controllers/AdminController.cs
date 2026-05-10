using Library_Management_System.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Library_Management_System.Controllers
{
    public class AdminController : Controller
    {
        LBMSContext db = new LBMSContext();
        //GET:Admin
        public ActionResult Book()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")//Login required & should be Admin login
            {
                return RedirectToAction("Login", "Login");
            }
            var books = db.Books.ToList();
            return View(books);
        }
        public ActionResult Create()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            return View();
        }
        [HttpPost]
        public ActionResult Create(Books book)
        {
            db.Books.Add(book);
            int x = db.SaveChanges();
            if (x > 0)
            {
                ViewBag.Success = "New book Created Successfully";
                ViewBag.Error = "";
                ModelState.Clear();
            }
            else
            {
                ViewBag.Error = "Not Created";
                ViewBag.Success = "";
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult Edit(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var editrow = db.Books.Where(model => model.BookId == id).FirstOrDefault();
            return View(editrow);
        }
        [HttpPost]
        public ActionResult Edit(Books book)
        {
            if (ModelState.IsValid == true)
            {
                db.Entry(book).State = EntityState.Modified;
                int x = db.SaveChanges();
                if (x > 0)
                {
                    ViewBag.Success = "Data Updated Successfully";
                    ViewBag.Error = "";
                    ModelState.Clear();
                }
            }
            else
            {
                ViewBag.Error = "Data are not updated";
                ViewBag.Success = "";
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult Details(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var detailsrow = db.Books.Where(model => model.BookId == id).FirstOrDefault();
            return View(detailsrow);
        }
        public ActionResult Delete(int id)
        {
            var book = db.Books.Where(model => model.BookId == id).FirstOrDefault();
            if (book != null)
            {
                db.Books.Remove(book);
                db.SaveChanges();
            }
            return RedirectToAction("Book", "Admin");
        }
        public ActionResult Staff()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            var sdata = db.Staffs.ToList();
            return View(sdata);
        }
        public ActionResult AddStaff()
        {
            if (Session["UserId"] == null)
            {
                return RedirectToAction("Login", "Login");
            }
            return View();
        }
        [HttpPost]
        public ActionResult AddStaff(Staff staff)
        {
            db.Staffs.Add(staff);
            int x = db.SaveChanges();
            if (x > 0)
            {
                ViewBag.Success = "New Staff added Successfully";
                ViewBag.Error = "";
                ModelState.Clear();
            }
            else
            {
                ViewBag.Error = "Not Added";
                ViewBag.Success = "";
                ModelState.Clear();
            }
            return View();
        }
        public ActionResult StaffEdit(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var editrow = db.Staffs.Where(model => model.StaffId == id).FirstOrDefault();
            return View(editrow);
        }
        [HttpPost]
        public ActionResult StaffEdit(Staff staff)
        {
            var existingStaff = db.Staffs.Find(staff.StaffId);
            if (existingStaff!=null)
            {
                existingStaff.StaffName = staff.StaffName;
                existingStaff.Dept = staff.Dept;
                existingStaff.Email = staff.Email;
                existingStaff.Address = staff.Address;
                existingStaff.Contact = staff.Contact;
                //db.Entry(existingStaff).State = EntityState.Modified;
                db.SaveChanges();
                ViewBag.Success = "Staff Details Updated Successfully";
                ViewBag.Error = "";
                return RedirectToAction("Staff", "Admin");
            }
            return View();
        }
            
        public ActionResult StaffDetails(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var detailsrow = db.Staffs.Where(model => model.StaffId == id).FirstOrDefault();
            return View(detailsrow);
        }
        public ActionResult StaffDelete(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var staffs = db.Staffs.Where(model => model.StaffId == id).FirstOrDefault();
            if (staffs != null)
            {
                db.Staffs.Remove(staffs);
                db.SaveChanges();
                ViewBag.Success = "Staff Deleted Successfully";
                ViewBag.Error = "";
            }
            return RedirectToAction("Staff", "Admin");
        }
        public ActionResult Student()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var student=db.Students.ToList();
            return View(student);
        }
        public ActionResult AddStudent()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            return View();
        }
        [HttpPost]
        public ActionResult AddStudent(Student stu)
        {
            if (ModelState.IsValid)
            {
                stu.Password = GetPassword(stu.Stu_Name, stu.AdmissionYear);
                db.Students.Add(stu);
                db.SaveChanges();
                ModelState.Clear();
                ViewBag.Success = "New Student Added Successfully";
                ViewBag.Error = "";
            }
            else
            {   
                ViewBag.Error = "Please fill all fields.";
                ViewBag.Success = "";
            }
            return View();

        }
        private string GetPassword(string name, int year)
        {
            string pass = name.Length >= 5 ? name.Substring(0, 5) : name;

            return pass + "@" + year.ToString();
        }
        public ActionResult EditStudent(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var editstudent=db.Students.Where(model=>model.Stu_Id == id).FirstOrDefault();  
            return View(editstudent);
        }
        [HttpPost]
        public ActionResult EditStudent(Student stu)
        {
            if (ModelState.IsValid)
            {
                db.Entry(stu).State=EntityState.Modified;
                db.SaveChanges();
                ViewBag.Success = "Student Details Updated Successfully";
                ViewBag.Error = "";
            }
            return View();
        }
        public ActionResult StudentDetails(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var studetails=db.Students.Where(model=>model.Stu_Id==id).FirstOrDefault(); 
            return View(studetails);
        }
       
        public ActionResult StudentDelete(int id)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var studelete=db.Students.Where(model=>model.Stu_Id==id).FirstOrDefault();
            if(studelete!=null)
            {
                db.Students.Remove(studelete);
                db.SaveChanges();
                ViewBag.Success = "Student Deleted Successfully";
                ViewBag.Error = "";
            }
            return RedirectToAction("Student");
        }
        public ActionResult GetStudentDetails()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var dept = db.Students
                .Select(s => new SelectListItem
                {
                    Text = s.Dept,
                    Value = s.Dept
                })
                .ToList();
            ViewBag.Dept = dept;
            return View();
        }
        [HttpPost]
        public ActionResult GetStudentDetails(string roll,string dept)
        {
            if(roll!=null && dept!=null)
            {
                var student = db.Students.Where(s => s.Roll_No.ToString() == roll && s.Dept == dept).FirstOrDefault();
                if(student!=null)
                {
                    return RedirectToAction("IssueBook", new {dept=student.Dept,roll=student.Roll_No});
                }
                else
                {
                    ViewBag.Error = "Invalid Roll Number Or Department.";
                    ViewBag.Success = "";
                    return View();
                }
            }
            else
            {
                ViewBag.Error = "Please provide both Roll Number and Department to search.";
                ViewBag.Success = "";
                return View();
            }
            
        }
        public ActionResult IssueBook(string dept,string roll)
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var std= db.Students.Where(s => s.Dept == dept && s.Roll_No.ToString() == roll).FirstOrDefault();   
            IssueBook book = new IssueBook()
            {
                Dept = std.Dept,
                Roll_No = std.Roll_No.ToString(),
                Stu_Name = std.Stu_Name,
                Semester = std.Semester,
                IssueDate = DateTime.Now.Date
               
            };
            var books = db.Books.Where(b => b.Dept == std.Dept).Select(b => new SelectListItem
            {
                Text = b.BookName,
                Value = b.BookId.ToString()
            }).ToList();
            ViewBag.Books = new SelectList(books,  "Value", "Text");
            return View(book);
        }
        [HttpPost]
        public ActionResult IssueBook(IssueBook ib)
        {
            ib.Status = "Issued";
            ib.BookName=db.Books.Where(b => b.BookId == ib.BookId).FirstOrDefault().BookName;
            ib.DueDate= ib.IssueDate.AddDays(14);
            db.IssueBooks.Add(ib);
            var book=db.Books.Where(b => b.BookId == ib.BookId).FirstOrDefault();
            if (book.Quantity > 0)
            {
                book.Quantity -= 1;
                db.SaveChanges();
                ViewBag.Success = "Book Issued Successfully.";
                ViewBag.Error = "";
                ModelState.Clear();
            }
            else
            {
                ViewBag.Error = "Book is not available.";
                ViewBag.Success = "";
                //ModelState.Clear();
            }

                var books = db.Books.Where(b => b.Dept == ib.Dept).Select(b => new SelectListItem
                {
                    Text = b.BookName,
                    Value = b.BookId.ToString()
                }).ToList();
            ViewBag.Books = new SelectList(books, "Value", "Text");
            return View(ib);
        }
        public ActionResult ReturnBook(int id)
        {
            var issuedBooks = db.IssueBooks.Where(b =>b.IssueId==id&& b.Status == "Issued").FirstOrDefault();
            if (issuedBooks != null)
            {
                var book = db.Books.Where(b => b.BookId == issuedBooks.BookId).FirstOrDefault();
                book.Quantity += 1;
                issuedBooks.Status = "Returned";
                issuedBooks.ReturnDate = DateTime.Now;
                db.SaveChanges();
                ViewBag.Success = "Book Returned Successfully.";
            }
            return RedirectToAction("IssuedList","Admin");
        }
        public ActionResult IssuedList()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var issuedBooks = db.IssueBooks.Where(ib => ib.Status == "Issued").ToList();
            return View(issuedBooks);
        }
        public ActionResult IssueHistory()
        {
            if (Session["UserId"] == null && Session["Usertype"].ToString() != "Admin")
            {
                return RedirectToAction("Login", "Login");
            }
            var history=db.IssueBooks.ToList();
            return View(history);
        }
    }
}
