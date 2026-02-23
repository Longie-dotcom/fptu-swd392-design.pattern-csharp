using SingletonPattern;

Console.WriteLine(AppConfig.Instance.AppName);
Console.WriteLine("Version: " + AppConfig.Instance.Version);

Logger.Instance.Log("Application started");

CourseRepository.Instance.AddCourse("Mathematics Grade 4");
CourseRepository.Instance.AddCourse("English Vocabulary");

CourseRepository.Instance.ListCourses();

Logger.Instance.Log("Program finished");