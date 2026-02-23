namespace SingletonPattern
{
    public sealed class AppConfig
    {
        private static readonly AppConfig _instance = new AppConfig();

        public static AppConfig Instance => _instance;

        public string AppName { get; }
        public string Version { get; }

        private AppConfig()
        {
            AppName = "AI Learning System";
            Version = "1.0";
        }
    }
}
