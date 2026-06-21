using Microsoft.Win32;

namespace WindowsFoulPlayer.Services
{
    public class StartupService
    {
        private const string RegistryRunPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "WindowsFoulPlayer";

        public void SetStartWithWindows(bool enabled)
        {
            using RegistryKey key = Registry.CurrentUser.CreateSubKey(RegistryRunPath);

            if (enabled)
            {
                string exePath = Application.ExecutablePath;
                key.SetValue(AppName, "\"" + exePath + "\"");
            }
            else
            {
                key.DeleteValue(AppName, false);
            }
        }
    }
}