using FacadePattern.Subsystems;

namespace FacadePattern.Facades
{
    public class CertificateFacade
    {
        private CourseService course = new CourseService();
        private CertificateService certificate = new CertificateService();
        private NotificationService notification = new NotificationService();

        public void GenerateCertificate(string user, string courseName)
        {
            course.Complete(courseName);
            certificate.Generate(user);
            notification.Send("Certificate ready");
        }
    }
}
