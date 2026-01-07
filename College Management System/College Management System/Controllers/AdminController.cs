using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace College_Management_System.Controllers
{
    public class AdminController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=CMS;Integrated Security=True;Encrypt=False;");

        // GET: Admin
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            // 🔐 Hard-coded admin credentials
            if (username == "admin" && password == "admin123")
            {
                Session["admin"] = "admin";
                return RedirectToAction("Dashboard");
            }
            else
            {
                ViewBag.Error = "Invalid Username or Password";
                return View();
            }
        }
        public ActionResult Dashboard()
        {
            if (Session["admin"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/admin/Login';</script>"
                );
            }
            return View();
        }
        public ActionResult StudentManagement()
        {
            if (Session["admin"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/admin/Login';</script>"
                );
            }
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT RegistrationId, FullName, RollNumber, Course, Semester, Mobile, Email,Profile FROM Registration",
                con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            return View(dt);
        }
        public ActionResult TeacherManagement()
        {
            if (Session["admin"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/admin/Login';</script>"
                );
            }
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT TeacherID,Department,FullName,MobileNumber,Email,Qualification,Profile FROM TeacherRegistration",
                con);

            DataTable dt = new DataTable();
            da.Fill(dt);
            con.Close();

            return View(dt);
        }
        public ActionResult AttendanceReports()
        {
            string query = @"
    SELECT 
        r.RollNumber,
        r.FullName,
        COUNT(DISTINCT a.AttendanceDate) AS TotalDays,
        SUM(CASE WHEN a.Status = 'Present' THEN 1 ELSE 0 END) AS PresentDays,
        SUM(CASE WHEN a.Status = 'Absent' THEN 1 ELSE 0 END) AS AbsentDays
    FROM Attendance a
    INNER JOIN Registration r ON a.RollNumber = r.RollNumber
    GROUP BY r.RollNumber, r.FullName
    ORDER BY r.RollNumber";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            return View(dt);
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}