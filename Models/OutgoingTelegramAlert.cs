using System;

namespace WindowsFoulPlayer.Models
{
    public class OutgoingTelegramAlert
    {
        public string CreatedAt { get; set; } = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        public string BotToken { get; set; } = "";
        public string ChatId { get; set; } = "";

        public string MessageText { get; set; } = "";

        public string ScreenshotPath { get; set; } = "disabled";
        public string WebcamPhotoPath { get; set; } = "disabled";
        public string LogFilePath { get; set; } = "disabled";

        public bool SendScreenshot { get; set; } = false;
        public bool SendWebcamPhoto { get; set; } = false;
        public bool SendLogFile { get; set; } = false;

        public int AttemptCount { get; set; } = 0;
        public string LastAttemptAt { get; set; } = "";
        public string LastError { get; set; } = "";
    }
}