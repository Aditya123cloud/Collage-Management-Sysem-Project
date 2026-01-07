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
    public class TeacherController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=CMS;Integrated Security=True;Encrypt=False;");

        // GET: Teacher
        public ActionResult Dashboard()
        {
            if (Session["TeacherId"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/Home/TeacherLogin';</script>"
                );
            }
            return View();
        }
        public ActionResult TakeAttendance()
        {
            if (Session["TeacherId"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/Home/TeacherLogin';</script>"
                );
            }

            DataTable dt = new DataTable();

            string query = "SELECT RegistrationId, FullName, RollNumber FROM Registration";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            ViewBag.students = dt;
            ViewBag.Course = "Diploma CSE";
            ViewBag.Semester = "5";

            return View();
        }


        [HttpPost]


      
        public ActionResult SaveAttendance(FormCollection form)
        {
            if (Session["TeacherId"] == null)
                return RedirectToAction("Index", "Home");

            int teacherId = Convert.ToInt32(Session["TeacherId"]);
            DateTime today = DateTime.Now.Date;

            foreach (string key in form.AllKeys)
            {
                if (key.StartsWith("att_"))
                {
                    // 1️⃣ RegistrationId nikalo
                    int regId = Convert.ToInt32(key.Replace("att_", ""));
                    string status = form[key]; // Present / Absent

                    // 2️⃣ EXACT RollNumber fetch karo
                    string rollQuery = "SELECT RollNumber FROM Registration WHERE RegistrationId = @rid";
                    SqlCommand rollCmd = new SqlCommand(rollQuery, con);
                    rollCmd.Parameters.AddWithValue("@rid", regId);

                    con.Open();
                    object rollObj = rollCmd.ExecuteScalar();
                    con.Close();

                    if (rollObj == null || rollObj == DBNull.Value)
                        continue; // safety

                    int rollNumber = Convert.ToInt32(rollObj);

                    // 3️⃣ Duplicate check (RollNumber + Date)
                    string checkQuery = @"SELECT COUNT(*) 
                                  FROM Attendance
                                  WHERE RollNumber = @roll AND AttendanceDate = @date";

                    SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                    checkCmd.Parameters.AddWithValue("@roll", rollNumber);
                    checkCmd.Parameters.AddWithValue("@date", today);

                    con.Open();
                    int exists = (int)checkCmd.ExecuteScalar();
                    con.Close();

                    // 4️⃣ Insert only if not exists
                    if (exists == 0)
                    {
                        string insertQuery = @"INSERT INTO Attendance
                (RollNumber, TeacherId, AttendanceDate, Status)
                VALUES (@roll, @tid, @date, @status)";

                        SqlCommand cmd = new SqlCommand(insertQuery, con);
                        cmd.Parameters.AddWithValue("@roll", rollNumber);
                        cmd.Parameters.AddWithValue("@tid", teacherId);
                        cmd.Parameters.AddWithValue("@date", today);
                        cmd.Parameters.AddWithValue("@status", status);

                        con.Open();
                        cmd.ExecuteNonQuery();
                        con.Close();
                    }
                }
            }

            return Content("<script>alert('Attendance saved successfully');location.href='/Teacher/Dashboard'</script>");
        }




        public ActionResult Profile()
        {
            if (Session["TeacherId"] == null)
            {
                return Content(
                    "<script>alert('Please login first');" +
                    "location.href='/Home/TeacherLogin';</script>"
                );
            }

            DataTable dt = new DataTable();

            string query = "SELECT * FROM TeacherRegistration WHERE TeacherID = @id";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", Session["TeacherId"]);

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }

            ViewBag.user = dt;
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