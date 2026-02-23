using FacadePattern.Subsystems;

namespace FacadePattern.Facades
{
    public class EnrollmentFacade
    {
        private AuthService auth = new AuthService();
        private PaymentService payment = new PaymentService();
        private CourseService course = new CourseService();
        private NotificationService notification = new NotificationService();

        public void EnrollStudent(string user, string courseName)
        {
            auth.Login(user);
            payment.Pay();
            course.Enroll(courseName);
            notification.Send("Enrollment successful");
        }
    }
}
