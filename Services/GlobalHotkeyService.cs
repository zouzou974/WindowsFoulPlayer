using System.Runtime.InteropServices;

namespace WindowsFoulPlayer.Services
{
    public class GlobalHotkeyService
    {
        public const int WM_HOTKEY = 0x0312;

        public const int MOD_ALT = 0x0001;
        public const int MOD_CONTROL = 0x0002;
        public const int MOD_SHIFT = 0x0004;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(
            IntPtr hWnd,
            int id,
            int fsModifiers,
            int vk
        );

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(
            IntPtr hWnd,
            int id
        );

        public bool Register(IntPtr windowHandle, int hotkeyId, string normalizedShortcut)
        {
            if (!TryParseShortcut(normalizedShortcut, out int modifiers, out Keys key))
            {
                return false;
            }

            return RegisterHotKey(
                windowHandle,
                hotkeyId,
                modifiers,
                (int)key
            );
        }

        public void Unregister(IntPtr windowHandle, int hotkeyId)
        {
            UnregisterHotKey(windowHandle, hotkeyId);
        }

        private bool TryParseShortcut(string normalizedShortcut, out int modifiers, out Keys key)
        {
            modifiers = 0;
            key = Keys.None;

            if (string.IsNullOrWhiteSpace(normalizedShortcut))
            {
                return false;
            }

            string[] parts = normalizedShortcut.Split('+');

            foreach (string rawPart in parts)
            {
                string part = rawPart.Trim().ToUpper();

                if (part == "CTRL" || part == "CONTROL")
                {
                    modifiers |= MOD_CONTROL;
                }
                else if (part == "ALT")
                {
                    modifiers |= MOD_ALT;
                }
                else if (part == "SHIFT")
                {
                    modifiers |= MOD_SHIFT;
                }
                else
                {
                    if (!Enum.TryParse(part, true, out key))
                    {
                        return false;
                    }
                }
            }

            return key != Keys.None;
        }
    }
}