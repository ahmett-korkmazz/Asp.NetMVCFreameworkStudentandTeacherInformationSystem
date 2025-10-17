using Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Areas.TeacherPanel.Controllers
{
    public class TeacherPanelController : Controller
    {
        TeachingContext db = new TeachingContext();
        // GET: TeacherPanel/TeacherPanel
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                // oturum yoksa girişe yönlendir
                return RedirectToAction("Index", "Teacher");
            }
            int teacherId;
            try
            {
                teacherId = Convert.ToInt32(Session["UserID"]);
            }
            catch
            {
                // session değeri beklenmeyense güvenlik amacıyla çıkış/giriş
                Session.Abandon();
                return RedirectToAction("Login", "Account");
            }

            var teacher = db.Teachers.FirstOrDefault(t => t.TeacherID == teacherId);
            if (teacher == null)
            {
                return HttpNotFound();
            }

            return View(teacher);
        }
    }
}