using System.Web.Mvc;

namespace Asp.NetMVCFreameworkStudentandTeacherInformationSystem.Areas.TeacherPanel
{
    public class TeacherPanelAreaRegistration : AreaRegistration 
    {
        public override string AreaName 
        {
            get 
            {
                return "TeacherPanel";
            }
        }

        public override void RegisterArea(AreaRegistrationContext context) 
        {
            context.MapRoute(
                "TeacherPanel_default",
                "TeacherPanel/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
            );
        }
    }
}