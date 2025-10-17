using System.ComponentModel.DataAnnotations;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Models
{
    public class Teacher
    {
        public int TeacherID { get; set; }
        [Display(Name = "Öğretmen Adı"), Required]
        public string TeacherName { get; set; }
        [Display(Name = "Öğretmen Soyad"), Required]
        public string TeacherSurname { get; set; }
        [Display(Name = "Öğretmen Email"), Required]
        public string TeacherEmail { get; set; }
        public string Teacherbranch { get; set; }
        [Display(Name = "Öğretmen Kullanıcı Adı"), Required]
        public string TeacherUsername { get; set; }
        [Display(Name = "Öğretmen Şifre"), Required]
        public string TeacherPassword { get; set; }
    }
}