// ---------------------------------------------
// ---------------- DEFINITION -----------------
// ---------------------------------------------
//The Facade design pattern is a structural pattern that provides a **SIMPLIFIED!!**,
//unified interface to a complex set of classes, library, or framework.
//It acts as a wrapper !!!!



// ---------------------------------------------
// -------- IF WE APPLY FACADE PATTERN ---------
// ---------------------------------------------
//using FacadePattern.Facades;

//var enrollment = new EnrollmentFacade();
//enrollment.EnrollStudent("Alice", "Mathematics");

//Console.WriteLine();

//var certificate = new CertificateFacade();
//certificate.GenerateCertificate("Alice", "Mathematics");



// ---------------------------------------------
// ------ IF WE DONT APPLY FACADE PATTERN ------
// ---------------------------------------------
//using FacadePattern.Subsystems;
//string user = "Alice";
//string course = "Mathematics";

//// Enrollment process (client must manage all steps)
//var auth = new AuthService();
//var payment = new PaymentService();
//var courseService = new CourseService();
//var notification = new NotificationService();

//auth.Login(user);
//payment.Pay();
//courseService.Enroll(course);
//notification.Send("Enrollment successful");

//Console.WriteLine();

//// Certificate process (again handled manually)
//var certificate = new CertificateService();

//courseService.Complete(course);
//certificate.Generate(user);
//notification.Send("Certificate ready");



// ---------------------------------------------
// ------------------ OUTPUT -------------------
// ---------------------------------------------
//User Alice logged in
//Payment completed
//Enrolled in Mathematics
//Notification: Enrollment successful

//Mathematics completed
//Certificate generated for Alice
//Notification: Certificate ready