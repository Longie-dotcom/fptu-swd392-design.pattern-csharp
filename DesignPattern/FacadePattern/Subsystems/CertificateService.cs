namespace FacadePattern.Subsystems
{
    public class CertificateService
    {
        public void Generate(string user)
        {
            Console.WriteLine($"Certificate generated for {user}");
        }
    }
}
