using Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models;
using System.Linq;
using System.Web.Mvc;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Areas.Admin.Controllers
{
    public class SchollController : Controller
    {
        TeachingContext db = new TeachingContext();
        // GET: Admin/Scholl
        public ActionResult Index()
        {
            if (Session["UserID"] == null)
            {
                // oturum yoksa girişe yönlendir
                return RedirectToAction("Index", "Admin");
            }
            TeacherAndStudent model = new TeacherAndStudent
            {
                Teachers = db.Teachers.ToList(),
                Students = db.Students.ToList()
            };

            return View(model);
        }
        //Öğretmen Bilgileri

        public ActionResult CreateTeacher()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateTeacher(Teacher teacher)
        {
            if (ModelState.IsValid)
            {
                db.Teachers.Add(teacher);
                db.SaveChanges();
                return RedirectToAction("CreateTeacher");
            }
            return View(teacher);
        }
        public ActionResult TeacherEdit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Teacher teacher = db.Teachers.Find(id);
            if (teacher == null)
            {
                return HttpNotFound();
            }
            return View(teacher);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult TeacherEdit(int? id, Teacher teacher)
        {
            if (id == null) return HttpNotFound();

            if (ModelState.IsValid)
            {
                var teacherInDb = db.Teachers.Find(id);
                if (teacherInDb == null) return HttpNotFound();

                // Sadece değişen alanları güncelle
                teacherInDb.TeacherName = teacher.TeacherName;
                teacherInDb.TeacherSurname = teacher.TeacherSurname;
                teacherInDb.TeacherEmail = teacher.TeacherEmail;
                teacherInDb.Teacherbranch = teacher.Teacherbranch;
                teacherInDb.TeacherUsername = teacher.TeacherUsername;
                teacherInDb.TeacherPassword = teacher.TeacherPassword;

                db.SaveChanges();
                return RedirectToAction("Index");
            }

            return View(teacher);
        }

        public ActionResult Teacherdetail(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Teacher teacher = db.Teachers.Find(id);
            if (teacher == null)
            {
                return HttpNotFound();
            }
            return View(teacher);
        }
        [HttpPost]
        public ActionResult TeacherDelete(int? id, Teacher teacher2)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Teacher teacher = db.Teachers.Find(id);
            if (teacher == null)
            {
                return HttpNotFound();
            }
            db.Entry(teacher).State = System.Data.Entity.EntityState.Deleted;
            db.SaveChanges();

            return RedirectToAction("Index", "Scholl");
        }
        //öğrevi Bİlgileri
        public ActionResult CreateStudent()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateStudent(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("CreateStudent");
            }
            return View(student);
        }
        public ActionResult StudentEdit(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }
        [HttpPost]
        public ActionResult StudentEdit(int? id, Student student)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            if (ModelState.IsValid)
            {
                var StudentInDb = db.Students.Find(id);
                if (StudentInDb == null) return HttpNotFound();
                StudentInDb.StudentName = student.StudentName;
                StudentInDb.StudentSurname = student.StudentSurname;
                StudentInDb.StudentClass = student.StudentClass;
                StudentInDb.StudentEmail = student.StudentEmail;
                StudentInDb.StudentUsername = student.StudentUsername;
                StudentInDb.StudentPassword = student.StudentPassword;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public ActionResult Studentdetail(int? id)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            return View(student);
        }
        [HttpPost]
        public ActionResult StudentDelete(int? id, Student student2)
        {
            if (id == null)
            {
                return HttpNotFound();
            }
            Student student = db.Students.Find(id);
            if (student == null)
            {
                return HttpNotFound();
            }
            db.Entry(student).State = System.Data.Entity.EntityState.Deleted;
            db.SaveChanges();

            return RedirectToAction("Index", "Scholl");
        }
    }
}