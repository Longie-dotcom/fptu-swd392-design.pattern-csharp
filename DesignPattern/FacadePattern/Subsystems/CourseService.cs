namespace FacadePattern.Subsystems
{
    public class CourseService
    {
        public void Enroll(string course)
        {
            Console.WriteLine($"Enrolled in {course}");
        }

        public void Complete(string course)
        {
            Console.WriteLine($"{course} completed");
        }
    }
}
