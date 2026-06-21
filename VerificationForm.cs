using WindowsFoulPlayer.Models;
using WindowsFoulPlayer.Services;

namespace WindowsFoulPlayer_v1._0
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

        public VerificationForm()
        {
            InitializeComponent();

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


        }



        private void StopMonitoringManually()
        {
            if (monitoringTimer != null)
            {
                monitoringTimer.Stop();
            }

            if (!string.IsNullOrWhiteSpace(activeLogFilePath))
            {
                LogService logService = new LogService();
                logService.AppendManualStopLog(activeLogFilePath);
            }

            UnregisterStopHotkeyIfNeeded();

            allowApplicationClose = true;
            Application.Exit();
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

                if (activeConfig.DebugMode)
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

            if (activeConfig.DebugMode)
            {
                MessageBox.Show("Repeated screenshot saved:\n" + screenshotPath);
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

            string machineName = Environment.MachineName;
            string windowsUsername = Environment.UserName;

            LogService initialLogService = new LogService();

            activeLogFilePath = initialLogService.CreateInitialSessionLog(
                activeSessionFolderPath,
                cause,
                machineName,
                windowsUsername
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

            if (config.WebcamEnabled)
            {
                WebcamService webcamService = new WebcamService();
                webcamPhotoPath = webcamService.CaptureWebcamPhoto(sessionFolderPath, config.WebcamDeviceIndex);

                LogService webcamLogService = new LogService();
                webcamLogService.AppendWebcamPhotoLog(activeLogFilePath, webcamPhotoPath);
            }

            NetworkInfoService networkInfoService = new NetworkInfoService();

            //string machineName = networkInfoService.GetMachineName();
            //string windowsUsername = networkInfoService.GetWindowsUsername();


            string publicIp = "disabled";

            if (config.PublicIpLookupEnabled)
            {
                publicIp = await networkInfoService.GetPublicIpAsync();
            }

            string approximateLocation = "disabled";

            if (config.PublicIpLookupEnabled && config.ApproximateLocationLookupEnabled)
            {
                IpLocationService ipLocationService = new IpLocationService();
                IpLocationInfo locationInfo = await ipLocationService.GetApproximateLocationAsync();

                approximateLocation = locationInfo.GetDisplayText();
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

                string telegramMessage =
                    "WindowsFoulPlayer alert\n\n" +
                    "Cause: " + cause + "\n" +
                    "Time: " + triggerTime + Environment.NewLine +
                    "Machine: " + machineName + "\n" +
                    "User: " + windowsUsername + "\n" +
                    "Public IP: " + publicIp + "\n" +
                    "Approx location: " + approximateLocation + Environment.NewLine +
                    "Session folder: " + sessionFolderPath;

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

                bool telegramFailed =   !telegramResult.Success ||     (telegramPhotoResult != null && !telegramPhotoResult.Success) ||     (telegramWebcamPhotoResult != null && !telegramWebcamPhotoResult.Success);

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


            // LogService logService = new LogService();
            //string logFilePath = logService.CreateSessionLog(                 sessionFolderPath,              cause,
            // screenshotPath,
            //machineName,
            //windowsUsername,
            //  publicIp, 
            //  telegramStatus,
            //  config.ScreenshotEnabled,
            // config.TelegramEnabled,
            //  config.PublicIpLookupEnabled,
            //  config.WebcamEnabled,
            //  config.WebcamDeviceIndex,
            //   webcamPhotoPath, approximateLocation
            //);
            // activeLogFilePath = logFilePath;

            if (config.DebugMode)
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

            if (config.RepeatedScreenshotsEnabled)
            {
                monitoringStartTime = DateTime.Now;

                monitoringTimer.Stop();
                monitoringTimer.Interval = config.ScreenshotIntervalSeconds * 1000;

                LogService monitoringStartedLogService = new LogService();

                monitoringStartedLogService.AppendMonitoringStartedLog(
                activeLogFilePath,
                config.ScreenshotIntervalSeconds,
                config.MaxMonitoringDurationMinutes
                );

                monitoringTimer.Start();

                if (config.DebugMode)
                {
                    MessageBox.Show("Monitoring session started.");
                }
            }
            else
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



            if (!stopHotkeyRegistered && config.DebugMode)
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
