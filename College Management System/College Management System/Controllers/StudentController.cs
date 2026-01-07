using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace College_Management_System.Controllers
{
    public class StudentController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=CMS;Integrated Security=True;Encrypt=False;");


        // GET: Student
        public ActionResult Dashboard()
        {
            if (Session["RollNumber"] == null)
                return Content(
                   "<script>alert('Please login first');" +
                   "location.href='/Home/StudentLogin';</script>"
               );
            return View();
        }
        public ActionResult Studentinfo()
        {
            if (Session["RollNumber"] == null)
                return Content(
                   "<script>alert('Please login first');" +
                   "location.href='/Home/StudentLogin';</script>"
               );

            DataTable dt = new DataTable();

            string query = "SELECT * FROM Registration WHERE RegistrationId = @id";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", Session["StudentId"]);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            ViewBag.user = dt;
            return View();
        }

        public ActionResult Attendance()
        {
            if (Session["RollNumber"] == null)
                return Content(
                   "<script>alert('Please login first');" +
                   "location.href='/Home/StudentLogin';</script>"
               );

            int roll = Convert.ToInt32(Session["RollNumber"]);

            string totalQuery = @"SELECT COUNT(DISTINCT AttendanceDate)
                          FROM Attendance
                          WHERE RollNumber=@roll";

            SqlCommand totalCmd = new SqlCommand(totalQuery, con);
            totalCmd.Parameters.AddWithValue("@roll", roll);
            con.Open();
            int totalDays = (int)totalCmd.ExecuteScalar();
            con.Close();

            string presentQuery = @"SELECT COUNT(*)
                            FROM Attendance
                            WHERE RollNumber=@roll AND Status='Present'";

            SqlCommand presentCmd = new SqlCommand(presentQuery, con);
            presentCmd.Parameters.AddWithValue("@roll", roll);
            con.Open();
            int presentDays = (int)presentCmd.ExecuteScalar();
            con.Close();

            string absentQuery = @"SELECT COUNT(*)
                           FROM Attendance
                           WHERE RollNumber=@roll AND Status='Absent'";

            SqlCommand absentCmd = new SqlCommand(absentQuery, con);
            absentCmd.Parameters.AddWithValue("@roll", roll);
            con.Open();
            int absentDays = (int)absentCmd.ExecuteScalar();
            con.Close();

            double percentage = totalDays > 0
                ? Math.Round((presentDays * 100.0) / totalDays, 2)
                : 0;

            ViewBag.TotalDays = totalDays;
            ViewBag.PresentDays = presentDays;
            ViewBag.AbsentDays = absentDays;
            ViewBag.Percentage = percentage;

            return View();
        }


        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            // Prevent browser back button access
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();

            return RedirectToAction("Login", "Home");
           
        }

    }
}