using System.Security.Cryptography;
using System.Text;

namespace WindowsFoulPlayer.Services
{
    public class ShortcutService
    {
        public string NormalizeShortcut(KeyEventArgs e)
        {
            string shortcut = "";

            if (e.Control)
            {
                shortcut += "CTRL+";
            }

            if (e.Alt)
            {
                shortcut += "ALT+";
            }

            if (e.Shift)
            {
                shortcut += "SHIFT+";
            }

            Keys keyCode = e.KeyCode;

            if (keyCode == Keys.ControlKey ||
                keyCode == Keys.ShiftKey ||
                keyCode == Keys.Menu)
            {
                return "";
            }

            shortcut += keyCode.ToString().ToUpper();

            return shortcut;
        }

        public string ProtectShortcut(string normalizedShortcut)
        {
            byte[] shortcutBytes = Encoding.UTF8.GetBytes(normalizedShortcut);

            byte[] protectedBytes = ProtectedData.Protect(
                shortcutBytes,
                null,
                DataProtectionScope.CurrentUser
            );

            return Convert.ToBase64String(protectedBytes);
        }

        public string UnprotectShortcut(string protectedShortcut)
        {
            try
            {
                byte[] protectedBytes = Convert.FromBase64String(protectedShortcut);

                byte[] shortcutBytes = ProtectedData.Unprotect(
                    protectedBytes,
                    null,
                    DataProtectionScope.CurrentUser
                );

                return Encoding.UTF8.GetString(shortcutBytes);
            }
            catch
            {
                return "";
            }
        }
    }
}