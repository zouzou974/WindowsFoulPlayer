using System.Drawing.Imaging;

namespace WindowsFoulPlayer.Services
{
    public class ScreenshotService
    {
        public string CaptureScreenshot(string sessionFolderPath)
        {
            string screenshotsFolderPath = Path.Combine(sessionFolderPath, "screenshots");
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string screenshotPath = Path.Combine(screenshotsFolderPath, "screenshot_" + timestamp + ".png");

            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;

            using (Bitmap bitmap = new Bitmap(screenBounds.Width, screenBounds.Height))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    graphics.CopyFromScreen(
                        screenBounds.Left,
                        screenBounds.Top,
                        0,
                        0,
                        screenBounds.Size
                    );
                }

                bitmap.Save(screenshotPath, ImageFormat.Png);
            }

            return screenshotPath;
        }
    }
}