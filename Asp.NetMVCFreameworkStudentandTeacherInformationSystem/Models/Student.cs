using System.ComponentModel.DataAnnotations;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models
{
    public class Student
    {
        public int StudentID { get; set; }
        [Display(Name = "Öğrenci Adı"), Required]
        public string StudentName { get; set; }
        [Display(Name = "Öğrenci Sınfı"), Required]
        public string StudentClass { get; set; }
        [Display(Name = "Öğrenci Soyad"), Required]
        public string StudentSurname { get; set; }
        [Display(Name = "Öğrenci Email"), Required]
        public string StudentEmail { get; set; }
        [Display(Name = "Öğrenci Kullanıcı Adı"), Required]
        public string StudentUsername { get; set; }
        [Display(Name = "Öğrenci Şifre"), Required]
        public string StudentPassword { get; set; }

    }
}