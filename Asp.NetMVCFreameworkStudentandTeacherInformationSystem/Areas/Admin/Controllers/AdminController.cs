using Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models;
using System;
using System.Linq;
using System.Web.Mvc;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Areas.Admin.Controllers
{
    public class AdminController : Controller
    {
        TeachingContext db = new TeachingContext();
        // GET: Admin/Admin
        public ActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string Email, string password)
        {
            var manager = db.Managers.FirstOrDefault(m => m.managerEmail == Email && m.managerPassword == password);
            if (manager != null)
            {

                Session["deger"] = "member";
                Session["Guid"] = Guid.NewGuid().ToString();
                Session["email"] = manager.managerEmail;
                Session["emailBottom"] = manager;
                Session["UserID"] = manager.managerID;
                return RedirectToAction("Index", "Scholl");
            }
            return View("Index");
        }

    }
}