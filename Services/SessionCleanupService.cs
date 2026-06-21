namespace WindowsFoulPlayer.Services
{
    public class SessionCleanupService
    {
        public int CleanupOldSessions(int retentionDays)
        {
            string sessionsFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "sessions"
            );

            if (!Directory.Exists(sessionsFolderPath))
            {
                return 0;
            }

            DateTime cutoffDate = DateTime.Now.AddDays(-retentionDays);

            string[] sessionFolders = Directory.GetDirectories(sessionsFolderPath);

            int deletedCount = 0;

            foreach (string sessionFolder in sessionFolders)
            {
                DateTime creationTime = Directory.GetCreationTime(sessionFolder);

                if (creationTime < cutoffDate)
                {
                    try
                    {
                        Directory.Delete(sessionFolder, true);
                        deletedCount++;
                    }
                    catch
                    {
                        // If a session folder is locked or cannot be deleted,
                        // we skip it and continue cleaning the others.
                    }
                }
            }

            return deletedCount;
        }
    }
}