namespace SingletonPattern
{
    public sealed class CourseRepository
    {
        private static readonly CourseRepository _instance = new CourseRepository();

        public static CourseRepository Instance => _instance;

        private List<string> courses = new List<string>();

        private CourseRepository() { }

        public void AddCourse(string course)
        {
            courses.Add(course);
            Logger.Instance.Log($"Course added: {course}");
        }

        public void ListCourses()
        {
            Console.WriteLine("\nCourses:");
            foreach (var c in courses)
                Console.WriteLine("- " + c);
        }
    }
}
