using Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Areas.TeacherPanel.Controllers
{
    public class TeacherController : Controller
    {
        TeachingContext db = new TeachingContext();
        // GET: TeacherPanel/Teacher
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Email, string password)
        {
            var teacher = db.Teachers.FirstOrDefault(t => t.TeacherEmail == Email && t.TeacherPassword == password);
            if (teacher != null)
            {

                Session["deger"] = "member";
                Session["Guid"] = Guid.NewGuid().ToString();
                Session["email"] = teacher.TeacherEmail;
                Session["emailBottom"] = teacher;
                Session["UserID"] = teacher.TeacherID;
                return RedirectToAction("Index", "TeacherPanel");
            }
            return View("Index");
        }
    }
}