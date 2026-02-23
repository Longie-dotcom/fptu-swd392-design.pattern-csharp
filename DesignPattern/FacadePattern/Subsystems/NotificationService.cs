namespace FacadePattern.Subsystems
{
    public class NotificationService
    {
        public void Send(string message)
        {
            Console.WriteLine($"Notification: {message}");
        }
    }
}
