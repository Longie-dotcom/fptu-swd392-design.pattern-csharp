namespace FacadePattern.Subsystems
{
    public class AuthService
    {
        public void Login(string user)
        {
            Console.WriteLine($"User {user} logged in");
        }
    }
}
