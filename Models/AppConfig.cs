namespace WindowsFoulPlayer.Models
{
    public class AppConfig
    {
        public string PasswordHash { get; set; } = "";

        public int CountdownSeconds { get; set; } = 30;

        public bool ScreenshotEnabled { get; set; } = true;

        public bool PublicIpLookupEnabled { get; set; } = true;

        public bool TelegramEnabled { get; set; } = false;

        public string TelegramBotToken { get; set; } = "";

        public string TelegramChatId { get; set; } = "";

        public bool RepeatedScreenshotsEnabled { get; set; } = false;

        public int ScreenshotIntervalSeconds { get; set; } = 60;

        public int MaxMonitoringDurationMinutes { get; set; } = 10;

        public bool DebugMode { get; set; } = false;

        public bool StartWithWindows { get; set; } = false;

        public bool SendInitialScreenshotToTelegram { get; set; } = false;

        public bool WebcamEnabled { get; set; } = false;

        public int WebcamDeviceIndex { get; set; } = 0;

        public bool SendWebcamPhotoToTelegram { get; set; } = true;

        public bool AutomaticSessionCleanupEnabled { get; set; } = false;
        public int SessionRetentionDays { get; set; } = 30;

        public bool ApproximateLocationLookupEnabled { get; set; } = true;

        public bool StopShortcutEnabled { get; set; } = false;
        public string StopShortcutProtected { get; set; } = "";

        public ScreenMonitoringMode ScreenMonitoringMode { get; set; } = ScreenMonitoringMode.Screenshots;

        public ScreenRecordingDurationMode ScreenRecordingDurationMode { get; set; } = ScreenRecordingDurationMode.WholeSession;

        public int ScreenRecordingFirstMinutes { get; set; } = 2;

        public int ScreenRecordingIntervalEveryMinutes { get; set; } = 5;

        public int ScreenRecordingIntervalDurationMinutes { get; set; } = 1;

        public int ScreenRecordingMaxFileSizeMB { get; set; } = 100;

        public WebcamMonitoringMode WebcamMonitoringMode { get; set; } = WebcamMonitoringMode.InitialPhotoOnly;

        public int WebcamRepeatedPhotoIntervalSeconds { get; set; } = 30;

        public WebcamRecordingDurationMode WebcamRecordingDurationMode { get; set; } = WebcamRecordingDurationMode.WholeSession;

        public int WebcamRecordingFirstMinutes { get; set; } = 2;

        public int WebcamRecordingMaxFileSizeMB { get; set; } = 200;

        public string WebcamDeviceName { get; set; } = "";
    }
}