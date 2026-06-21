namespace WindowsFoulPlayer.Services
{
    public class SessionService
    {
        public string CreateSessionFolder(string triggerCause)
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            string baseFolder = Path.Combine(appDataPath, "WindowsFoulPlayer", "sessions");

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

            string sessionFolderName = timestamp + "_" + triggerCause;

            string sessionFolderPath = Path.Combine(baseFolder, sessionFolderName);

            Directory.CreateDirectory(sessionFolderPath);
            Directory.CreateDirectory(Path.Combine(sessionFolderPath, "screenshots"));
            Directory.CreateDirectory(Path.Combine(sessionFolderPath, "logs"));
            Directory.CreateDirectory(Path.Combine(sessionFolderPath, "webcam"));

            return sessionFolderPath;
        }
    }
}