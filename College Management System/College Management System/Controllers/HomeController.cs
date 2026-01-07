using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace College_Management_System.Controllers
{
    
    public class HomeController : Controller
    {
        SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=CMS;Integrated Security=True;Encrypt=False;");
        public ActionResult Index()
        {
            return View();
        }



        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";

            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }
        public ActionResult Registration()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Registration(string name, string roll, DateTime? dob, string course, string sem, string phone, string email, string password, string confirmpass, string address, HttpPostedFileBase photo)

        {
            if (password != confirmpass)
            {
                return Content("<script>alert('Password not matched');history.back();</script>");
            }
            // 🔹 default photo name
            string photoName = "default.png";

            // 🔹 photo check
            if (photo != null && photo.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Content/profile/");

                // ✅ folder exists check
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                photoName = photo.FileName;

                // 🔹 save photo
                photo.SaveAs(Path.Combine(folderPath, photoName));
            }


            string query = @"INSERT INTO Registration
                    (FullName, RollNumber, DOB, Course, Semester, Mobile, Email, Password, ConfirmPassword, Address, Profile)
                    VALUES
                    (@name, @roll, @dob, @course, @sem, @phone, @email, @password, @confirmpass, @address, @photo)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@roll", roll);
            cmd.Parameters.AddWithValue("@dob", dob);
            cmd.Parameters.AddWithValue("@course", course);
            cmd.Parameters.AddWithValue("@sem", sem);
            cmd.Parameters.AddWithValue("@phone", phone);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@password", password); // hash later
            cmd.Parameters.AddWithValue("@confirmpass", confirmpass); // hash later
            cmd.Parameters.AddWithValue("@address", address);
            cmd.Parameters.AddWithValue("@photo", photoName); 

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return Content("<script>alert('Registration Successful 🌸🌸🌸');location.href='/Home/Index'</script>");
        }

        public ActionResult Forgot()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Forgot(string email, string password, string confirm)
        {
            // 🔹 Basic validation
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(confirm))
            {
                return Content("<script>alert('All fields are required');history.back();</script>");
            }

            if (password != confirm)
            {
                return Content("<script>alert('Password match nahi kar raha');history.back();</script>");
            }


            SqlCommand cmd = new SqlCommand(
                "UPDATE Registration SET Password=@p, ConfirmPassword=@c WHERE Email=@e", con);

            cmd.Parameters.AddWithValue("@p", password);
            cmd.Parameters.AddWithValue("@c", confirm);
            cmd.Parameters.AddWithValue("@e", email);

            con.Open();
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            if (rows > 0)
            {
                // ✅ SUCCESS ALERT + REDIRECT TO LOGIN
                return Content("<script>alert('Password updated successfully');window.location='/Home/Index';</script>");
            }
            else
            {
                return Content("<script>alert('Email database me nahi mila');history.back();</script>");
            }
        }
        public ActionResult TeacherRegistration()
        {
            return View();
        }
        [HttpPost]
        public ActionResult TeacherRegistration(string name, string teacherid,  string department, string designation, string mobile, string email, string password, string confirmpass, string qualification, HttpPostedFileBase photo)

        {
            if (password != confirmpass)
            {
                return Content("<script>alert('Password not matched');history.back();</script>");
            }
            // 🔹 default photo name
            string photoName = "default.png";

            // 🔹 photo check
            if (photo != null && photo.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Content/profile/");

                // ✅ folder exists check
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                photoName = photo.FileName;

                // 🔹 save photo
                photo.SaveAs(Path.Combine(folderPath, photoName));
            }


            string query = @"INSERT INTO TeacherRegistration
                    (FullName, TeacherID, Department,  Designation, MobileNumber, Email, Qualification, Password, ConfirmPassword, Profile)
                    VALUES
                    (@name, @teacherid, @department, @designation, @mobile, @email, @qualification, @password, @confirmpass, @photo)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@teacherid", teacherid);
            cmd.Parameters.AddWithValue("@department", department);
            cmd.Parameters.AddWithValue("@designation", designation);
            cmd.Parameters.AddWithValue("@mobile", mobile);
            cmd.Parameters.AddWithValue("@email", email);
            cmd.Parameters.AddWithValue("@qualification", qualification);
            cmd.Parameters.AddWithValue("@password", password); // hash later
            cmd.Parameters.AddWithValue("@confirmpass", confirmpass); // hash later
            cmd.Parameters.AddWithValue("@photo", photoName);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            return Content("<script>alert('Registration Successful 🌸🌸🌸');location.href='/Home/Index'</script>");
        }

        public ActionResult StudentLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult StudentLogin(string username, string password)
        {
            string query = @"SELECT RegistrationId, FullName, RollNumber
                     FROM Registration
                     WHERE FullName = @username AND Password = @password";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                Session["StudentId"] = dr["RegistrationId"];
                Session["StudentName"] = dr["FullName"];
                Session["RollNumber"] = dr["RollNumber"]; // ✅ NOW IT WORKS

                con.Close();
                return RedirectToAction("Dashboard", "Student");
            }
            else
            {
                con.Close();
                return Content("<script>alert('Invalid username and password');location.href='/Home/Index'</script>");
            }
        }



        public ActionResult TeacherLogin()
        {
            return View();
        }
        [HttpPost]
        public ActionResult TeacherLogin(string username, string password)
        {
            string query = @"SELECT TeacherID, FullName 
                     FROM TeacherRegistration 
                     WHERE FullName = @username AND Password = @password";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@username", username);
            cmd.Parameters.AddWithValue("@password", password);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                // ✅ 1️⃣ SESSION SET (MOST IMPORTANT)
                Session["TeacherId"] = dr["TeacherID"];
                Session["TeacherName"] = dr["FullName"];

                con.Close();

                // ✅ 2️⃣ MVC WAY REDIRECT
                return RedirectToAction("Dashboard", "Teacher");
            }
            else
            {
                con.Close();
                return Content("<script>alert('Invalid username and password');location.href='/Home/Index'</script>");

            }
        }
    }
}