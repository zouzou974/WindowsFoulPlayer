using WindowsFoulPlayer.Models;
using WindowsFoulPlayer.Services;

namespace WindowsFoulPlayer
{

    public partial class VerificationForm : Form
    {
        private int countdownSeconds = 30;
        private System.Windows.Forms.Timer countdownTimer;
        private bool identityVerified = false;
        private bool protocolTriggered = false;
        private bool allowApplicationClose = false;
        private System.Windows.Forms.Timer monitoringTimer;
        private DateTime monitoringStartTime;
        private string activeSessionFolderPath = "";
        private AppConfig? activeConfig;
        private string activeLogFilePath = "";
        private GlobalHotkeyService? globalHotkeyService;
        private const int STOP_HOTKEY_ID = 9001;
        private bool stopHotkeyRegistered = false;
        private string activeScreenRecordingFolderPath = "";
        private ScreenRecordingService? screenRecordingService;
        private System.Windows.Forms.Timer screenRecordingTimer;
        private DateTime screenRecordingStartTime;
        private DateTime nextScreenRecordingIntervalStartTime;
        private bool waitingForNextScreenRecordingInterval = false;
        private string activeWebcamRecordingFolderPath = "";
        private System.Windows.Forms.Timer webcamRepeatedPhotoTimer;
        private WebcamRecordingService? webcamRecordingService;
        private System.Windows.Forms.Timer webcamRecordingTimer;
        private DateTime webcamRecordingStartTime;

        public VerificationForm()
        {
            InitializeComponent();
            this.Text = "WindowsFoulPlayer";

            ConfigService configService = new ConfigService();
            AppConfig config = configService.LoadConfig();

            countdownSeconds = config.CountdownSeconds;
            countdownLabel.Text = countdownSeconds.ToString();

            countdownTimer = new System.Windows.Forms.Timer();
            countdownTimer.Interval = 1000;
            countdownTimer.Tick += CountdownTimer_Tick;
            countdownTimer.Start();

            monitoringTimer = new System.Windows.Forms.Timer();
            monitoringTimer.Tick += MonitoringTimer_Tick;
            screenRecordingService = new ScreenRecordingService();
            screenRecordingTimer = new System.Windows.Forms.Timer();
            screenRecordingTimer.Interval = 5000;
            screenRecordingTimer.Tick += ScreenRecordingTimer_Tick;

            webcamRepeatedPhotoTimer = new System.Windows.Forms.Timer();
            webcamRepeatedPhotoTimer.Tick += WebcamRepeatedPhotoTimer_Tick;

            webcamRecordingService = new WebcamRecordingService();

            webcamRecordingTimer = new System.Windows.Forms.Timer();
            webcamRecordingTimer.Interval = 5000;
            webcamRecordingTimer.Tick += WebcamRecordingTimer_Tick;

        }

        private bool IsDebugAllowed(AppConfig config)
        {
#if DEBUG
            return config.DebugMode;
#else
            return false;
#endif
        }

        private void StopMonitoringManually()
        {
            if (monitoringTimer != null)
            {
                monitoringTimer.Stop();
            }

            if (screenRecordingTimer != null)
            {
                screenRecordingTimer.Stop();
            }

            if (screenRecordingService != null && screenRecordingService.IsRecording)
            {
                screenRecordingService.StopRecording();

                if (!string.IsNullOrWhiteSpace(activeLogFilePath))
                {
                    LogService screenRecordingStopLogService = new LogService();
                    screenRecordingStopLogService.AppendScreenRecordingStoppedLog(
                        activeLogFilePath,
                        "manual stop"
                    );
                }
            }

            if (!string.IsNullOrWhiteSpace(activeLogFilePath))
            {
                LogService logService = new LogService();
                logService.AppendManualStopLog(activeLogFilePath);
            }

            if (webcamRepeatedPhotoTimer != null)
            {
                webcamRepeatedPhotoTimer.Stop();
            }

            if (webcamRecordingTimer != null)
            {
                webcamRecordingTimer.Stop();
            }

            if (webcamRecordingService != null && webcamRecordingService.IsRecording)
            {
                webcamRecordingService.StopRecording();

                if (!string.IsNullOrWhiteSpace(activeLogFilePath))
                {
                    LogService logService = new LogService();

                    logService.AppendWebcamRecordingStoppedLog(
                        activeLogFilePath,
                        "manual stop"
                    );
                }
            }

            UnregisterStopHotkeyIfNeeded();

            allowApplicationClose = true;
            Application.Exit();
        }

        private void StartRepeatedScreenshotsIfEnabled(AppConfig config)
        {
            if (config.ScreenMonitoringMode != ScreenMonitoringMode.Screenshots)
            {
                return;
            }

            if (!config.RepeatedScreenshotsEnabled)
            {
                return;
            }

            monitoringStartTime = DateTime.Now;

            monitoringTimer.Stop();
            monitoringTimer.Interval = config.ScreenshotIntervalSeconds * 1000;

            LogService monitoringStartedLogService = new LogService();

            monitoringStartedLogService.AppendMonitoringStartedLog(
                activeLogFilePath,
                config.ScreenshotIntervalSeconds,
                config.MaxMonitoringDurationMinutes
            );

            LogService webcamModeLogService = new LogService();

            string webcamMonitoringModeText = "disabled";

            if (config.WebcamEnabled)
            {
                if (config.WebcamMonitoringMode == WebcamMonitoringMode.InitialPhotoOnly)
                {
                    webcamMonitoringModeText = "initial photo only";
                }
                else if (config.WebcamMonitoringMode == WebcamMonitoringMode.RepeatedPhotos)
                {
                    webcamMonitoringModeText = "repeated photos";
                }
                else if (config.WebcamMonitoringMode == WebcamMonitoringMode.VideoRecording)
                {
                    webcamMonitoringModeText = "video recording";
                }
            }

            webcamModeLogService.AppendWebcamMonitoringModeLog(
                activeLogFilePath,
                webcamMonitoringModeText
            );

            if (config.WebcamEnabled &&
                config.WebcamMonitoringMode == WebcamMonitoringMode.RepeatedPhotos)
            {
                webcamModeLogService.AppendWebcamRepeatedPhotoIntervalLog(
                    activeLogFilePath,
                    config.WebcamRepeatedPhotoIntervalSeconds
                );
            }

            if (config.WebcamEnabled &&
                config.WebcamMonitoringMode == WebcamMonitoringMode.VideoRecording)
            {
                string webcamRecordingDurationModeText = "whole session";

                if (config.WebcamRecordingDurationMode == WebcamRecordingDurationMode.FirstMinutes)
                {
                    webcamRecordingDurationModeText =
                        "first minutes: " + config.WebcamRecordingFirstMinutes + " minute(s)";
                }

                webcamModeLogService.AppendWebcamRecordingDurationModeLog(
                    activeLogFilePath,
                    webcamRecordingDurationModeText
                );
            }

            monitoringTimer.Start();

            if (IsDebugAllowed(config))
            {
                MessageBox.Show("Monitoring session started.");
            }
        }

        private void StartScreenRecordingIfEnabled(AppConfig config)
        {
            if (config.ScreenMonitoringMode != ScreenMonitoringMode.ScreenRecording)
            {
                return;
            }

            if (screenRecordingService == null)
            {
                return;
            }

            bool started = screenRecordingService.StartRecording(
                activeScreenRecordingFolderPath
            );

            LogService screenRecordingLogService = new LogService();

            if (started)
            {
                screenRecordingStartTime = DateTime.Now;
                waitingForNextScreenRecordingInterval = false;

                if (config.ScreenRecordingDurationMode == ScreenRecordingDurationMode.Interval)
                {
                    nextScreenRecordingIntervalStartTime =
                        screenRecordingStartTime.AddMinutes(config.ScreenRecordingIntervalEveryMinutes);
                }

                screenRecordingLogService.AppendScreenRecordingStartedLog(
                    activeLogFilePath,
                    screenRecordingService.CurrentVideoFilePath
                );

                screenRecordingTimer.Start();
            }
            else
            {
                screenRecordingLogService.AppendScreenRecordingStoppedLog(
                    activeLogFilePath,
                    "failed to start"
                );
            }
        }

        private void StartRepeatedWebcamPhotosIfEnabled(AppConfig config)
        {
            if (!config.WebcamEnabled)
            {
                return;
            }

            if (config.WebcamMonitoringMode != WebcamMonitoringMode.RepeatedPhotos)
            {
                return;
            }

            webcamRepeatedPhotoTimer.Stop();
            webcamRepeatedPhotoTimer.Interval = config.WebcamRepeatedPhotoIntervalSeconds * 1000;

            LogService logService = new LogService();

            logService.AppendWebcamRepeatedPhotoMonitoringStartedLog(
                activeLogFilePath,
                config.WebcamRepeatedPhotoIntervalSeconds
            );

            webcamRepeatedPhotoTimer.Start();
        }

        private void StartWebcamRecordingIfEnabled(AppConfig config)
        {
            if (!config.WebcamEnabled)
            {
                return;
            }

            if (config.WebcamMonitoringMode != WebcamMonitoringMode.VideoRecording)
            {
                return;
            }

            if (webcamRecordingService == null)
            {
                return;
            }

            bool started = webcamRecordingService.StartRecording(
                activeWebcamRecordingFolderPath,
                config.WebcamDeviceName
            );

            LogService logService = new LogService();

            if (started)
            {
                webcamRecordingStartTime = DateTime.Now;

                logService.AppendWebcamRecordingStartedLog(
                    activeLogFilePath,
                    webcamRecordingService.CurrentVideoFilePath
                );

                webcamRecordingTimer.Start();
            }
            else
            {
                logService.AppendWebcamRecordingStoppedLog(
                    activeLogFilePath,
                    "failed to start"
                );
            }
        }

        private void WebcamRecordingTimer_Tick(object? sender, EventArgs e)
        {
            if (activeConfig == null)
            {
                webcamRecordingTimer.Stop();
                return;
            }

            if (webcamRecordingService == null)
            {
                webcamRecordingTimer.Stop();
                return;
            }

            if (!webcamRecordingService.IsRecording)
            {
                webcamRecordingTimer.Stop();
                return;
            }

            TimeSpan elapsedRecordingTime = DateTime.Now - webcamRecordingStartTime;

            if (activeConfig.WebcamRecordingDurationMode == WebcamRecordingDurationMode.FirstMinutes &&
                elapsedRecordingTime.TotalMinutes >= activeConfig.WebcamRecordingFirstMinutes)
            {
                webcamRecordingService.StopRecording();
                webcamRecordingTimer.Stop();

                LogService logService = new LogService();

                logService.AppendWebcamRecordingStoppedLog(
                    activeLogFilePath,
                    "first minutes duration reached: " + activeConfig.WebcamRecordingFirstMinutes + " minute(s)"
                );

                return;
            }

            if (webcamRecordingService.HasReachedFileSizeLimit(activeConfig.WebcamRecordingMaxFileSizeMB))
            {
                webcamRecordingService.StopRecording();
                webcamRecordingTimer.Stop();

                LogService logService = new LogService();

                logService.AppendWebcamRecordingFileSizeLimitLog(
                    activeLogFilePath,
                    activeConfig.WebcamRecordingMaxFileSizeMB
                );

                return;
            }
        }

        private void MonitoringTimer_Tick(object? sender, EventArgs e)
        {
            if (activeConfig == null)
            {
                monitoringTimer.Stop();
                allowApplicationClose = true;
                UnregisterStopHotkeyIfNeeded();
                Application.Exit();
                return;
            }

            TimeSpan elapsedTime = DateTime.Now - monitoringStartTime;

            if (elapsedTime.TotalMinutes >= activeConfig.MaxMonitoringDurationMinutes)
            {
                monitoringTimer.Stop();

                LogService monitoringEndLogService = new LogService();
                monitoringEndLogService.AppendMonitoringEndedLog(activeLogFilePath, elapsedTime);

                if (IsDebugAllowed(activeConfig))
                {
                    MessageBox.Show("Monitoring session ended.");
                }

                allowApplicationClose = true;
                UnregisterStopHotkeyIfNeeded();
                Application.Exit();
                return;
            }

            ScreenshotService screenshotService = new ScreenshotService();

            string screenshotPath = screenshotService.CaptureScreenshot(activeSessionFolderPath);

            LogService logService = new LogService();
            logService.AppendRepeatedScreenshotLog(activeLogFilePath, screenshotPath);

            if (IsDebugAllowed(activeConfig))
            {
                MessageBox.Show("Repeated screenshot saved:\n" + screenshotPath);
            }
        }

        private void WebcamRepeatedPhotoTimer_Tick(object? sender, EventArgs e)
        {
            if (activeConfig == null)
            {
                webcamRepeatedPhotoTimer.Stop();
                return;
            }

            if (!activeConfig.WebcamEnabled)
            {
                webcamRepeatedPhotoTimer.Stop();
                return;
            }

            if (activeConfig.WebcamMonitoringMode != WebcamMonitoringMode.RepeatedPhotos)
            {
                webcamRepeatedPhotoTimer.Stop();
                return;
            }

            WebcamService webcamService = new WebcamService();

            string webcamPhotoPath = webcamService.CaptureWebcamPhoto(
                activeSessionFolderPath,
                activeConfig.WebcamDeviceIndex
            );

            LogService logService = new LogService();

            logService.AppendWebcamRepeatedPhotoLog(
                activeLogFilePath,
                webcamPhotoPath
            );
        }
        private void ScreenRecordingTimer_Tick(object? sender, EventArgs e)
        {
            if (activeConfig == null)
            {
                screenRecordingTimer.Stop();
                return;
            }

            if (screenRecordingService == null)
            {
                screenRecordingTimer.Stop();
                return;
            }

            if (!screenRecordingService.IsRecording)
            {
                if (activeConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.Interval &&
                    waitingForNextScreenRecordingInterval &&
                    DateTime.Now >= nextScreenRecordingIntervalStartTime)
                {
                    bool restarted = screenRecordingService.StartRecording(
                        activeScreenRecordingFolderPath
                    );

                    LogService restartLogService = new LogService();

                    if (restarted)
                    {
                        screenRecordingStartTime = DateTime.Now;
                        waitingForNextScreenRecordingInterval = false;

restartLogService.AppendScreenRecordingStartedLog(
                            activeLogFilePath,
                            screenRecordingService.CurrentVideoFilePath
                        );
                    }
                    else
                    {
                        restartLogService.AppendScreenRecordingStoppedLog(
                            activeLogFilePath,
                            "interval restart failed"
                        );

                        screenRecordingTimer.Stop();
                    }
                }

                return;
            }

            TimeSpan elapsedRecordingTime = DateTime.Now - screenRecordingStartTime;

            if (activeConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.FirstMinutes &&
                elapsedRecordingTime.TotalMinutes >= activeConfig.ScreenRecordingFirstMinutes)
            {
                screenRecordingService.StopRecording();
                screenRecordingTimer.Stop();

                LogService logService = new LogService();

                logService.AppendScreenRecordingStoppedLog(
                    activeLogFilePath,
                    "first minutes duration reached: " + activeConfig.ScreenRecordingFirstMinutes + " minute(s)"
                );

                logService.AppendMonitoringEndedAutomaticallyAfterScreenRecordingLog(
                    activeLogFilePath
                );

                UnregisterStopHotkeyIfNeeded();

                allowApplicationClose = true;
                Application.Exit();

                return;
            }

            if (activeConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.Interval &&
    elapsedRecordingTime.TotalMinutes >= activeConfig.ScreenRecordingIntervalDurationMinutes)
            {
                screenRecordingService.StopRecording();

                waitingForNextScreenRecordingInterval = true;

                nextScreenRecordingIntervalStartTime =
                    DateTime.Now.AddMinutes(activeConfig.ScreenRecordingIntervalEveryMinutes);

                LogService logService = new LogService();

                logService.AppendScreenRecordingStoppedLog(
                    activeLogFilePath,
                    "interval duration reached: " + activeConfig.ScreenRecordingIntervalDurationMinutes + " minute(s)"
                );

                return;
            }

            if (screenRecordingService.HasReachedFileSizeLimit(activeConfig.ScreenRecordingMaxFileSizeMB))
            {
                screenRecordingService.StopRecording();
                screenRecordingTimer.Stop();

                LogService logService = new LogService();

                logService.AppendScreenRecordingFileSizeLimitLog(
                    activeLogFilePath,
                    activeConfig.ScreenRecordingMaxFileSizeMB
                );

                logService.AppendMonitoringEndedAutomaticallyAfterScreenRecordingLog(
                    activeLogFilePath
                );

                UnregisterStopHotkeyIfNeeded();

                allowApplicationClose = true;
                Application.Exit();

                return;
            }
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            _ = TriggerProtocol("cancel_button_clicked");
        }

        private async Task TriggerProtocol(string cause)
        {
            if (protocolTriggered)
            {
                return;
            }

            protocolTriggered = true;
            countdownTimer.Stop();

ConfigService configService = new ConfigService();
            AppConfig config = configService.LoadConfig();
            activeConfig = config;

            this.Hide();

            RegisterStopHotkeyIfEnabled(config);

            SessionService sessionService = new SessionService();
            string sessionFolderPath = sessionService.CreateSessionFolder(cause);

            activeSessionFolderPath = sessionFolderPath;

            activeWebcamRecordingFolderPath = Path.Combine(
    activeSessionFolderPath,
    "webcam_recordings"
);

            Directory.CreateDirectory(activeWebcamRecordingFolderPath);

            activeScreenRecordingFolderPath = Path.Combine(activeSessionFolderPath, "screen_recordings");

            Directory.CreateDirectory(activeScreenRecordingFolderPath);

            string machineName = Environment.MachineName;
            string windowsUsername = Environment.UserName;

            LogService initialLogService = new LogService();

            activeLogFilePath = initialLogService.CreateInitialSessionLog(
                activeSessionFolderPath,
                cause,
                machineName,
                windowsUsername
            );

            LogService screenRecordingFolderLogService = new LogService();

            screenRecordingFolderLogService.AppendScreenRecordingFolderLog(
                activeLogFilePath,
                activeScreenRecordingFolderPath
            );

            LogService webcamRecordingFolderLogService = new LogService();

            webcamRecordingFolderLogService.AppendWebcamRecordingFolderLog(
                activeLogFilePath,
                activeWebcamRecordingFolderPath
            );

            string screenshotPath = "disabled";

            if (config.ScreenshotEnabled)
            {
                ScreenshotService screenshotService = new ScreenshotService();
                screenshotPath = screenshotService.CaptureScreenshot(sessionFolderPath);

                LogService screenshotLogService = new LogService();
                screenshotLogService.AppendInitialScreenshotLog(activeLogFilePath, screenshotPath);
            }

            string webcamPhotoPath = "disabled";

            if (config.WebcamEnabled &&
                config.WebcamMonitoringMode != WebcamMonitoringMode.VideoRecording)
            {
                WebcamService webcamService = new WebcamService();
                webcamPhotoPath = webcamService.CaptureWebcamPhoto(sessionFolderPath, config.WebcamDeviceIndex);

                LogService webcamLogService = new LogService();
                webcamLogService.AppendWebcamPhotoLog(activeLogFilePath, webcamPhotoPath);
            }

            StartRepeatedScreenshotsIfEnabled(config);

            StartScreenRecordingIfEnabled(config);

            StartRepeatedWebcamPhotosIfEnabled(config);

            StartWebcamRecordingIfEnabled(config);

            NetworkInfoService networkInfoService = new NetworkInfoService();

            string publicIp = "disabled";

            if (config.PublicIpLookupEnabled)
            {
                publicIp = await networkInfoService.GetPublicIpAsync();
            }

            string approximateLocation = "disabled";

            bool publicIpAvailable =
                !string.IsNullOrWhiteSpace(publicIp) &&
                publicIp.Trim() != "unavailable";

            if (config.PublicIpLookupEnabled &&
                config.ApproximateLocationLookupEnabled &&
                publicIpAvailable)
            {
                IpLocationService ipLocationService = new IpLocationService();
                IpLocationInfo locationInfo = await ipLocationService.GetApproximateLocationAsync();

                approximateLocation = locationInfo.GetDisplayText();

                if (string.IsNullOrWhiteSpace(approximateLocation))
                {
                    approximateLocation = "unavailable";
                }
            }
            else if (config.PublicIpLookupEnabled && config.ApproximateLocationLookupEnabled)
            {
                approximateLocation = "unavailable";
            }

            LogService networkLogService = new LogService();

            networkLogService.AppendNetworkInfoLog(
                activeLogFilePath,
                publicIp,
                approximateLocation
            );

            string telegramStatus = "disabled";
            string photoStatus = "disabled";
            string webcamPhotoStatus = "disabled";

            if (config.TelegramEnabled)
            {
                TelegramService telegramService = new TelegramService();

                string botToken = config.TelegramBotToken;
                string chatId = config.TelegramChatId;
                string triggerTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                string screenRecordingTelegramInfo = "";

                if (config.ScreenMonitoringMode == ScreenMonitoringMode.ScreenRecording)
                {
                    screenRecordingTelegramInfo =
                        "Screen monitoring mode: screen recording" + Environment.NewLine +
                        "Screen recordings folder: " + activeScreenRecordingFolderPath + Environment.NewLine;
                }
                else
                {
                    screenRecordingTelegramInfo =
                        "Screen monitoring mode: screenshots" + Environment.NewLine;
                }

                string webcamMonitoringTelegramInfo = "";

                if (config.WebcamEnabled)
                {
                    if (config.WebcamMonitoringMode == WebcamMonitoringMode.InitialPhotoOnly)
                    {
                        webcamMonitoringTelegramInfo =
                            "Webcam monitoring mode: initial photo only" + Environment.NewLine;
                    }
                    else if (config.WebcamMonitoringMode == WebcamMonitoringMode.RepeatedPhotos)
                    {
                        webcamMonitoringTelegramInfo =
                            "Webcam monitoring mode: repeated photos" + Environment.NewLine +
                            "Webcam repeated photo interval: " + config.WebcamRepeatedPhotoIntervalSeconds + " second(s)" + Environment.NewLine;
                    }
                    else if (config.WebcamMonitoringMode == WebcamMonitoringMode.VideoRecording)
                    {
                        webcamMonitoringTelegramInfo =
                            "Webcam monitoring mode: video recording" + Environment.NewLine +
                            "Webcam recordings folder: " + activeWebcamRecordingFolderPath + Environment.NewLine;
                    }
                }
                else
                {
                    webcamMonitoringTelegramInfo =
                        "Webcam monitoring mode: disabled" + Environment.NewLine;
                }

                string telegramMessage =
                    "WindowsFoulPlayer alert\n\n" +
                    "Cause: " + cause + "\n" +
                    "Time: " + triggerTime + Environment.NewLine +
                    "Machine: " + machineName + "\n" +
                    "User: " + windowsUsername + "\n" +
                    "Public IP: " + publicIp + "\n" +
                    "Approx location: " + approximateLocation + Environment.NewLine + screenRecordingTelegramInfo + webcamMonitoringTelegramInfo + "Session folder: " + sessionFolderPath;

                NotificationResult telegramResult = await telegramService.SendTextMessageAsync(
                    botToken,
                    chatId,
                    telegramMessage
                );

                NotificationResult? telegramPhotoResult = null;
                NotificationResult? telegramWebcamPhotoResult = null;

                if (config.ScreenshotEnabled && config.SendInitialScreenshotToTelegram && screenshotPath != "disabled")
                {
                    telegramPhotoResult = await telegramService.SendPhotoAsync(
                        botToken,
                        chatId,
                        screenshotPath,
                        "Screenshot captured by WindowsFoulPlayer"
                    );
                }

                if (config.WebcamEnabled && config.SendWebcamPhotoToTelegram && webcamPhotoPath != "disabled" && !webcamPhotoPath.StartsWith("failed"))
                {
                    telegramWebcamPhotoResult = await telegramService.SendPhotoAsync(
                        botToken,
                        chatId,
                        webcamPhotoPath,
                        "Webcam photo captured by WindowsFoulPlayer"
                    );
                }

                photoStatus = telegramPhotoResult == null
                    ? "disabled"
                    : (telegramPhotoResult.Success ? "sent" : "failed - " + telegramPhotoResult.ErrorMessage);

                webcamPhotoStatus = telegramWebcamPhotoResult == null
                    ? "disabled"
                    : (telegramWebcamPhotoResult.Success ? "sent" : "failed - " + telegramWebcamPhotoResult.ErrorMessage);

                telegramStatus = telegramResult.Success
                    ? "sent"
                    : "failed - " + telegramResult.ErrorMessage;

                bool telegramFailed = !telegramResult.Success || (telegramPhotoResult != null && !telegramPhotoResult.Success) || (telegramWebcamPhotoResult != null && !telegramWebcamPhotoResult.Success);

                if (telegramFailed)
                {
                    OutgoingTelegramAlert pendingAlert = new OutgoingTelegramAlert
                    {
                        BotToken = botToken,
                        ChatId = chatId,
                        MessageText = telegramMessage,

                        ScreenshotPath = screenshotPath,
                        WebcamPhotoPath = webcamPhotoPath,
                        LogFilePath = activeLogFilePath,

                        SendScreenshot =
                            config.ScreenshotEnabled &&
                            config.SendInitialScreenshotToTelegram &&
                            screenshotPath != "disabled",

                        SendWebcamPhoto =
                            config.WebcamEnabled &&
                            config.SendWebcamPhotoToTelegram &&
                            webcamPhotoPath != "disabled" &&
                            !webcamPhotoPath.StartsWith("failed"),

                        SendLogFile = false,

                        AttemptCount = 0,
                        LastError = telegramStatus
                    };

                    OutgoingTelegramService outgoingTelegramService = new OutgoingTelegramService();
                    string pendingFilePath = outgoingTelegramService.SavePendingAlert(pendingAlert);

                    telegramStatus += " | Queued: " + pendingFilePath;
                }

}

            LogService telegramLogService = new LogService();

            telegramLogService.AppendTelegramStatusLog(
                activeLogFilePath,
                telegramStatus,
                photoStatus,
                webcamPhotoStatus
            );

if (IsDebugAllowed(config))
            {
                MessageBox.Show(
                    "Protocole déclenché.\nCause : " + cause +
                    "\nMachine : " + machineName +
                    "\nUtilisateur : " + windowsUsername +
                    "\nIP publique : " + publicIp +
                    "\n\nDossier créé :\n" + sessionFolderPath +
                    "\n\nScreenshot créé :\n" + screenshotPath +
                    "\n\nLog créé :\n" + activeLogFilePath +
                    "\n\nTelegram envoyé : " + telegramStatus,
                    "WindowsFoulPlayer"
                );
            }

            bool shouldKeepApplicationRunning =
    config.ScreenMonitoringMode == ScreenMonitoringMode.ScreenRecording ||
    (config.ScreenMonitoringMode == ScreenMonitoringMode.Screenshots &&
        config.RepeatedScreenshotsEnabled) ||
    (config.WebcamEnabled &&
        config.WebcamMonitoringMode == WebcamMonitoringMode.RepeatedPhotos) ||
    (config.WebcamEnabled &&
        config.WebcamMonitoringMode == WebcamMonitoringMode.VideoRecording);

            if (!shouldKeepApplicationRunning)
            {
                UnregisterStopHotkeyIfNeeded();

                allowApplicationClose = true;
                Application.Exit();
            }

        }

        private void confirmButton_Click(object sender, EventArgs e)
        {
            ConfigService configService = new ConfigService();
            AppConfig config = configService.LoadConfig();

            PasswordService passwordService = new PasswordService();

            if (passwordService.VerifyPassword(passwordTextBox.Text, config.PasswordHash))
            {
                identityVerified = true;
                countdownTimer.Stop();

                DialogResult result = MessageBox.Show(
                    "Identité vérifiée.\n\nVoulez-vous ouvrir la configuration ?",
                    "Identité vérifiée",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    this.Hide();

                    using SetupForm setupForm = new SetupForm();
                    setupForm.ShowDialog();
                }

                allowApplicationClose = true;
                Application.Exit();
            }
            else
            {
                _ = TriggerProtocol("incorrect_password");
            }
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            countdownSeconds--;
            countdownLabel.Text = countdownSeconds.ToString();

            if (countdownSeconds <= 0)
            {
                countdownTimer.Stop();
                _ = TriggerProtocol("countdown_timeout");
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (identityVerified || allowApplicationClose)
            {
                base.OnFormClosing(e);
                return;
            }

            if (!protocolTriggered)
            {
                e.Cancel = true;
                _ = TriggerProtocol("window_closed");
                return;
            }

            base.OnFormClosing(e);
        }

private void RegisterStopHotkeyIfEnabled(AppConfig config)
        {
            if (stopHotkeyRegistered)
            {
                return;
            }

            if (!config.StopShortcutEnabled)
            {

                return;
            }

            if (string.IsNullOrWhiteSpace(config.StopShortcutProtected))
            {

                return;
            }

            ShortcutService shortcutService = new ShortcutService();

            string normalizedShortcut = shortcutService.UnprotectShortcut(
                config.StopShortcutProtected
            );

            if (string.IsNullOrWhiteSpace(normalizedShortcut))
            {

                return;
            }

globalHotkeyService = new GlobalHotkeyService();

            stopHotkeyRegistered = globalHotkeyService.Register(
                this.Handle,
                STOP_HOTKEY_ID,
                normalizedShortcut
            );

if (!stopHotkeyRegistered && IsDebugAllowed(config))
            {
                MessageBox.Show("Impossible d'enregistrer le raccourci d'arrêt.");
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == GlobalHotkeyService.WM_HOTKEY)
            {
                int hotkeyId = m.WParam.ToInt32();

                if (hotkeyId == STOP_HOTKEY_ID)
                {
                    StopMonitoringManually();
                    return;
                }
            }

            base.WndProc(ref m);
        }

private void UnregisterStopHotkeyIfNeeded()
        {
            if (!stopHotkeyRegistered)
            {
                return;
            }

            if (globalHotkeyService == null)
            {
                return;
            }

            globalHotkeyService.Unregister(this.Handle, STOP_HOTKEY_ID);
            stopHotkeyRegistered = false;
        }

    }
}
