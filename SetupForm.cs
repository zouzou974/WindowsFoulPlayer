using System.Data;
using WindowsFoulPlayer;
using WindowsFoulPlayer.Models;
using WindowsFoulPlayer.Services;

namespace WindowsFoulPlayer
{
    public partial class SetupForm : Form
    {
        private string stopShortcutProtected = "";
        private AppConfig? existingConfig;
        public SetupForm()
        {
            InitializeComponent();

            this.Text = "WindowsFoulPlayer - Configuration";

            ConfigureDebugControlsVisibility();
            LoadWebcamDevices();

            LoadExistingConfigIntoForm();

            telegramEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            screenshotEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            repeatedScreenshotsEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            webcamEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            automaticSessionCleanupEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            publicIpLookupEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            stopShortcutEnabledCheckBox.CheckedChanged += MainOption_CheckedChanged;
            screenshotsModeRadioButton.CheckedChanged += MainOption_CheckedChanged;
            screenRecordingModeRadioButton.CheckedChanged += MainOption_CheckedChanged;

            screenRecordingWholeSessionRadioButton.CheckedChanged += MainOption_CheckedChanged;
            screenRecordingFirstMinutesRadioButton.CheckedChanged += MainOption_CheckedChanged;
            screenRecordingIntervalRadioButton.CheckedChanged += MainOption_CheckedChanged;

            webcamInitialPhotoOnlyRadioButton.CheckedChanged += MainOption_CheckedChanged;
            webcamRepeatedPhotosRadioButton.CheckedChanged += MainOption_CheckedChanged;
            webcamVideoRecordingRadioButton.CheckedChanged += MainOption_CheckedChanged;

            webcamRecordingWholeSessionRadioButton.CheckedChanged += MainOption_CheckedChanged;
            webcamRecordingFirstMinutesRadioButton.CheckedChanged += MainOption_CheckedChanged;

            UpdateControlStates();
        }

        private void ConfigureDebugControlsVisibility()
        {
#if DEBUG
            debugModeCheckBox.Visible = true;
            debugModeCheckBox.Enabled = true;
#else
            debugModeCheckBox.Checked = false;
            debugModeCheckBox.Visible = false;
            debugModeCheckBox.Enabled = false;
#endif
        }

        private bool IsDebugModeAllowedInCurrentBuild()
        {
#if DEBUG
            return debugModeCheckBox.Checked;
#else
            return false;
#endif
        }
        private void LoadWebcamDevices()
        {
            WebcamService webcamService = new WebcamService();

            var webcams = webcamService.GetAvailableWebcams();

            webcamDeviceComboBox.Items.Clear();

            foreach (var webcam in webcams)
            {
                webcamDeviceComboBox.Items.Add(webcam);
            }

            if (webcamDeviceComboBox.Items.Count > 0)
            {
                webcamDeviceComboBox.SelectedIndex = 0;
            }
        }

        private void LoadExistingConfigIntoForm()
        {
            ConfigService configService = new ConfigService();

            if (!configService.ConfigExists())
            {
                return;
            }

            existingConfig = configService.LoadConfig();

            passwordTextBox.Text = "";
            confirmPasswordTextBox.Text = "";

            countdownSecondsTextBox.Text = existingConfig.CountdownSeconds.ToString();

            screenshotEnabledCheckBox.Checked = existingConfig.ScreenshotEnabled;
            repeatedScreenshotsEnabledCheckBox.Checked = existingConfig.RepeatedScreenshotsEnabled;
            screenshotIntervalSecondsTextBox.Text = existingConfig.ScreenshotIntervalSeconds.ToString();
            maxMonitoringDurationMinutesTextBox.Text = existingConfig.MaxMonitoringDurationMinutes.ToString();

            webcamEnabledCheckBox.Checked = existingConfig.WebcamEnabled;

            for (int i = 0; i < webcamDeviceComboBox.Items.Count; i++)
            {
                if (webcamDeviceComboBox.Items[i] is WebcamDevice webcamDevice)
                {
                    bool sameName =
                        !string.IsNullOrWhiteSpace(existingConfig.WebcamDeviceName) &&
                        webcamDevice.Name == existingConfig.WebcamDeviceName;

                    bool sameIndex =
                        webcamDevice.Index == existingConfig.WebcamDeviceIndex;

                    if (sameName || sameIndex)
                    {
                        webcamDeviceComboBox.SelectedIndex = i;
                        break;
                    }
                }
            }

            telegramEnabledCheckBox.Checked = existingConfig.TelegramEnabled;
            telegramBotTokenTextBox.Text = existingConfig.TelegramBotToken;
            telegramChatIdTextBox.Text = existingConfig.TelegramChatId;
            sendInitialScreenshotToTelegramCheckBox.Checked = existingConfig.SendInitialScreenshotToTelegram;
            sendWebcamPhotoToTelegramCheckBox.Checked = existingConfig.SendWebcamPhotoToTelegram;

            publicIpLookupEnabledCheckBox.Checked = existingConfig.PublicIpLookupEnabled;
            approximateLocationLookupEnabledCheckBox.Checked = existingConfig.ApproximateLocationLookupEnabled;
            startWithWindowsCheckBox.Checked = existingConfig.StartWithWindows;

            automaticSessionCleanupEnabledCheckBox.Checked = existingConfig.AutomaticSessionCleanupEnabled;
            sessionRetentionDaysNumericUpDown.Value = existingConfig.SessionRetentionDays;

            screenshotsModeRadioButton.Checked =
    existingConfig.ScreenMonitoringMode == ScreenMonitoringMode.Screenshots;

            screenRecordingModeRadioButton.Checked =
                existingConfig.ScreenMonitoringMode == ScreenMonitoringMode.ScreenRecording;

            screenRecordingWholeSessionRadioButton.Checked =
                existingConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.WholeSession;

            screenRecordingFirstMinutesRadioButton.Checked =
                existingConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.FirstMinutes;

            screenRecordingIntervalRadioButton.Checked =
                existingConfig.ScreenRecordingDurationMode == ScreenRecordingDurationMode.Interval;

            screenRecordingFirstMinutesTextBox.Text =
                existingConfig.ScreenRecordingFirstMinutes.ToString();

            screenRecordingIntervalEveryMinutesTextBox.Text =
                existingConfig.ScreenRecordingIntervalEveryMinutes.ToString();

            screenRecordingIntervalDurationMinutesTextBox.Text =
                existingConfig.ScreenRecordingIntervalDurationMinutes.ToString();

            screenRecordingMaxFileSizeMBTextBox.Text =
                existingConfig.ScreenRecordingMaxFileSizeMB.ToString();

            debugModeCheckBox.Checked = existingConfig.DebugMode;

            stopShortcutEnabledCheckBox.Checked = existingConfig.StopShortcutEnabled;
            stopShortcutProtected = existingConfig.StopShortcutProtected;

            webcamInitialPhotoOnlyRadioButton.Checked =
    existingConfig.WebcamMonitoringMode == WebcamMonitoringMode.InitialPhotoOnly;

            webcamRepeatedPhotosRadioButton.Checked =
                existingConfig.WebcamMonitoringMode == WebcamMonitoringMode.RepeatedPhotos;

            webcamVideoRecordingRadioButton.Checked =
                existingConfig.WebcamMonitoringMode == WebcamMonitoringMode.VideoRecording;

            webcamRepeatedPhotoIntervalSecondsTextBox.Text =
                existingConfig.WebcamRepeatedPhotoIntervalSeconds.ToString();

            webcamRecordingWholeSessionRadioButton.Checked =
                existingConfig.WebcamRecordingDurationMode == WebcamRecordingDurationMode.WholeSession;

            webcamRecordingFirstMinutesRadioButton.Checked =
                existingConfig.WebcamRecordingDurationMode == WebcamRecordingDurationMode.FirstMinutes;

            webcamRecordingFirstMinutesTextBox.Text =
                existingConfig.WebcamRecordingFirstMinutes.ToString();

            webcamRecordingMaxFileSizeMBTextBox.Text =
                existingConfig.WebcamRecordingMaxFileSizeMB.ToString();

            if (!string.IsNullOrWhiteSpace(stopShortcutProtected))
            {
                stopShortcutStatusLabel.Text = "Raccourci déjà configuré";
            }
            else
            {
                stopShortcutStatusLabel.Text = "Aucun raccourci configuré";
            }
        }

        private void saveConfigButton_Click(object sender, EventArgs e)
        {


            string passwordHash = "";

            bool passwordFieldsAreEmpty =
                string.IsNullOrWhiteSpace(passwordTextBox.Text) &&
                string.IsNullOrWhiteSpace(confirmPasswordTextBox.Text);

            if (passwordFieldsAreEmpty && existingConfig != null)
            {
                passwordHash = existingConfig.PasswordHash;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(passwordTextBox.Text))
                {
                    MessageBox.Show("Le mot de passe ne peut pas être vide.");
                    return;
                }

                if (passwordTextBox.Text != confirmPasswordTextBox.Text)
                {
                    MessageBox.Show("Les mots de passe ne correspondent pas.");
                    return;
                }

                PasswordService passwordService = new PasswordService();
                passwordHash = passwordService.HashPassword(passwordTextBox.Text);
            }


            AppConfig defaultConfig = new AppConfig();

            int countdownSeconds;

            if (string.IsNullOrWhiteSpace(countdownSecondsTextBox.Text))
            {
                countdownSeconds = defaultConfig.CountdownSeconds;
            }
            else if (!int.TryParse(countdownSecondsTextBox.Text, out countdownSeconds))
            {
                MessageBox.Show("La durée du compte à rebours doit être un nombre.");
                return;
            }

            if (countdownSeconds <= 0)
            {
                MessageBox.Show("La durée du compte à rebours doit être supérieure à 0.");
                return;
            }

            int screenshotIntervalSeconds;

            if (string.IsNullOrWhiteSpace(screenshotIntervalSecondsTextBox.Text))
            {
                screenshotIntervalSeconds = defaultConfig.ScreenshotIntervalSeconds;
            }
            else if (!int.TryParse(screenshotIntervalSecondsTextBox.Text, out screenshotIntervalSeconds))
            {
                MessageBox.Show("Screenshot interval must be a number.");
                return;
            }

            if (screenshotIntervalSeconds <= 0)
            {
                MessageBox.Show("Screenshot interval must be greater than 0.");
                return;
            }

            int maxMonitoringDurationMinutes;

            if (string.IsNullOrWhiteSpace(maxMonitoringDurationMinutesTextBox.Text))
            {
                maxMonitoringDurationMinutes = defaultConfig.MaxMonitoringDurationMinutes;
            }
            else if (!int.TryParse(maxMonitoringDurationMinutesTextBox.Text, out maxMonitoringDurationMinutes))
            {
                MessageBox.Show("Max monitoring duration must be a number.");
                return;
            }

            if (maxMonitoringDurationMinutes <= 0)
            {
                MessageBox.Show("Max monitoring duration must be greater than 0.");
                return;
            }

            int webcamDeviceIndex = defaultConfig.WebcamDeviceIndex;
            string webcamDeviceName = defaultConfig.WebcamDeviceName;

            if (webcamDeviceComboBox.SelectedItem is WebcamDevice selectedWebcam)
            {
                webcamDeviceIndex = selectedWebcam.Index;
                webcamDeviceName = selectedWebcam.Name;
            }
            else if (webcamEnabledCheckBox.Checked)
            {
                MessageBox.Show("Veuillez sélectionner une webcam.");
                return;
            }


            if (telegramEnabledCheckBox.Checked)
            {
                if (string.IsNullOrWhiteSpace(telegramBotTokenTextBox.Text))
                {
                    MessageBox.Show("Le token Telegram est obligatoire si Telegram est activé.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(telegramChatIdTextBox.Text))
                {
                    MessageBox.Show("Le Chat ID Telegram est obligatoire si Telegram est activé.");
                    return;
                }
            }


            if (stopShortcutEnabledCheckBox.Checked && string.IsNullOrWhiteSpace(stopShortcutProtected))
            {
                MessageBox.Show(
                    "Veuillez définir un raccourci secret d'arrêt avant de sauvegarder.",
                    "Raccourci manquant",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (stopShortcutEnabledCheckBox.Checked && string.IsNullOrWhiteSpace(stopShortcutProtected) && existingConfig != null)
            {
                stopShortcutProtected = existingConfig.StopShortcutProtected;
            }

            ScreenMonitoringMode screenMonitoringMode =
    screenshotsModeRadioButton.Checked
        ? ScreenMonitoringMode.Screenshots
        : ScreenMonitoringMode.ScreenRecording;

            ScreenRecordingDurationMode screenRecordingDurationMode = ScreenRecordingDurationMode.WholeSession;

            if (screenRecordingFirstMinutesRadioButton.Checked)
            {
                screenRecordingDurationMode = ScreenRecordingDurationMode.FirstMinutes;
            }
            else if (screenRecordingIntervalRadioButton.Checked)
            {
                screenRecordingDurationMode = ScreenRecordingDurationMode.Interval;
            }

            int screenRecordingFirstMinutes;

            if (!int.TryParse(screenRecordingFirstMinutesTextBox.Text, out screenRecordingFirstMinutes))
            {
                MessageBox.Show("La durée des premières minutes doit être un nombre.");
                return;
            }

            if (screenRecordingFirstMinutes <= 0)
            {
                MessageBox.Show("La durée des premières minutes doit être supérieure à 0.");
                return;
            }

            int screenRecordingIntervalEveryMinutes;

            if (!int.TryParse(screenRecordingIntervalEveryMinutesTextBox.Text, out screenRecordingIntervalEveryMinutes))
            {
                MessageBox.Show("L'intervalle d'enregistrement écran doit être un nombre.");
                return;
            }

            if (screenRecordingIntervalEveryMinutes <= 0)
            {
                MessageBox.Show("L'intervalle d'enregistrement écran doit être supérieur à 0.");
                return;
            }

            int screenRecordingIntervalDurationMinutes;

            if (!int.TryParse(screenRecordingIntervalDurationMinutesTextBox.Text, out screenRecordingIntervalDurationMinutes))
            {
                MessageBox.Show("La durée d'enregistrement par intervalle doit être un nombre.");
                return;
            }

            if (screenRecordingIntervalDurationMinutes <= 0)
            {
                MessageBox.Show("La durée d'enregistrement par intervalle doit être supérieure à 0.");
                return;
            }

            int screenRecordingMaxFileSizeMB;

            if (!int.TryParse(screenRecordingMaxFileSizeMBTextBox.Text, out screenRecordingMaxFileSizeMB))
            {
                MessageBox.Show("La taille maximale de la vidéo doit être un nombre.");
                return;
            }

            if (screenRecordingMaxFileSizeMB <= 0)
            {
                MessageBox.Show("La taille maximale de la vidéo doit être supérieure à 0.");
                return;
            }

            WebcamMonitoringMode webcamMonitoringMode = WebcamMonitoringMode.InitialPhotoOnly;

            if (webcamRepeatedPhotosRadioButton.Checked)
            {
                webcamMonitoringMode = WebcamMonitoringMode.RepeatedPhotos;
            }
            else if (webcamVideoRecordingRadioButton.Checked)
            {
                webcamMonitoringMode = WebcamMonitoringMode.VideoRecording;
            }

            WebcamRecordingDurationMode webcamRecordingDurationMode =
                webcamRecordingWholeSessionRadioButton.Checked
                    ? WebcamRecordingDurationMode.WholeSession
                    : WebcamRecordingDurationMode.FirstMinutes;

            int webcamRepeatedPhotoIntervalSeconds;

            if (!int.TryParse(webcamRepeatedPhotoIntervalSecondsTextBox.Text, out webcamRepeatedPhotoIntervalSeconds))
            {
                MessageBox.Show("L'intervalle des photos webcam répétées doit être un nombre.");
                return;
            }

            if (webcamRepeatedPhotoIntervalSeconds <= 0)
            {
                MessageBox.Show("L'intervalle des photos webcam répétées doit être supérieur à 0.");
                return;
            }

            int webcamRecordingFirstMinutes;

            if (!int.TryParse(webcamRecordingFirstMinutesTextBox.Text, out webcamRecordingFirstMinutes))
            {
                MessageBox.Show("La durée des premières minutes de vidéo webcam doit être un nombre.");
                return;
            }

            if (webcamRecordingFirstMinutes <= 0)
            {
                MessageBox.Show("La durée des premières minutes de vidéo webcam doit être supérieure à 0.");
                return;
            }

            int webcamRecordingMaxFileSizeMB;

            if (!int.TryParse(webcamRecordingMaxFileSizeMBTextBox.Text, out webcamRecordingMaxFileSizeMB))
            {
                MessageBox.Show("La taille maximale de la vidéo webcam doit être un nombre.");
                return;
            }

            if (webcamRecordingMaxFileSizeMB <= 0)
            {
                MessageBox.Show("La taille maximale de la vidéo webcam doit être supérieure à 0.");
                return;
            }

            AppConfig config = new AppConfig
            {
                PasswordHash = passwordHash,
                CountdownSeconds = countdownSeconds,
                ScreenshotEnabled = screenshotEnabledCheckBox.Checked,
                PublicIpLookupEnabled = publicIpLookupEnabledCheckBox.Checked,
                ApproximateLocationLookupEnabled = approximateLocationLookupEnabledCheckBox.Checked,
                TelegramEnabled = telegramEnabledCheckBox.Checked,
                TelegramBotToken = telegramBotTokenTextBox.Text.Trim(),
                TelegramChatId = telegramChatIdTextBox.Text.Trim(),
                RepeatedScreenshotsEnabled = repeatedScreenshotsEnabledCheckBox.Checked,
                ScreenshotIntervalSeconds = screenshotIntervalSeconds,
                MaxMonitoringDurationMinutes = maxMonitoringDurationMinutes,
                DebugMode = IsDebugModeAllowedInCurrentBuild(),
                StartWithWindows = startWithWindowsCheckBox.Checked,
                SendInitialScreenshotToTelegram = sendInitialScreenshotToTelegramCheckBox.Checked,
                WebcamEnabled = webcamEnabledCheckBox.Checked,
                WebcamDeviceIndex = webcamDeviceIndex,
                WebcamDeviceName = webcamDeviceName,
                SendWebcamPhotoToTelegram = sendWebcamPhotoToTelegramCheckBox.Checked,
                AutomaticSessionCleanupEnabled = automaticSessionCleanupEnabledCheckBox.Checked,
                SessionRetentionDays = (int)sessionRetentionDaysNumericUpDown.Value,
                StopShortcutEnabled = stopShortcutEnabledCheckBox.Checked,
                StopShortcutProtected = stopShortcutEnabledCheckBox.Checked ? stopShortcutProtected : "",
                ScreenMonitoringMode = screenMonitoringMode,
                ScreenRecordingDurationMode = screenRecordingDurationMode,
                ScreenRecordingFirstMinutes = screenRecordingFirstMinutes,
                ScreenRecordingIntervalEveryMinutes = screenRecordingIntervalEveryMinutes,
                ScreenRecordingIntervalDurationMinutes = screenRecordingIntervalDurationMinutes,
                ScreenRecordingMaxFileSizeMB = screenRecordingMaxFileSizeMB,
                WebcamMonitoringMode = webcamMonitoringMode,
                WebcamRepeatedPhotoIntervalSeconds = webcamRepeatedPhotoIntervalSeconds,
                WebcamRecordingDurationMode = webcamRecordingDurationMode,
                WebcamRecordingFirstMinutes = webcamRecordingFirstMinutes,
                WebcamRecordingMaxFileSizeMB = webcamRecordingMaxFileSizeMB,

            };

            ConfigService configService = new ConfigService();
            configService.SaveConfig(config);

            StartupService startupService = new StartupService();
            startupService.SetStartWithWindows(config.StartWithWindows);

            MessageBox.Show("Configuration enregistrée.");

            Application.Exit();
        }

        private async void testTelegramButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(telegramBotTokenTextBox.Text))
            {
                MessageBox.Show("Le token Telegram est vide.");
                return;
            }

            if (string.IsNullOrWhiteSpace(telegramChatIdTextBox.Text))
            {
                MessageBox.Show("Le Chat ID Telegram est vide.");
                return;
            }

            TelegramService telegramService = new TelegramService();

            NotificationResult result = await telegramService.SendTextMessageAsync(
                telegramBotTokenTextBox.Text.Trim(),
                telegramChatIdTextBox.Text.Trim(),
                "WindowsFoulPlayer test message."
            );

            if (result.Success)
            {
                MessageBox.Show("Message Telegram envoyé avec succès.");
            }
            else
            {
                MessageBox.Show("Échec de l'envoi Telegram.\n\n" + result.ErrorMessage);
            }
        }

        private void UpdateControlStates()
        {
            bool telegramEnabled = telegramEnabledCheckBox.Checked;
            bool screenshotEnabled = screenshotEnabledCheckBox.Checked;
            bool repeatedScreenshotsEnabled = repeatedScreenshotsEnabledCheckBox.Checked;
            bool webcamEnabled = webcamEnabledCheckBox.Checked;

            bool automaticSessionCleanupEnabled = automaticSessionCleanupEnabledCheckBox.Checked;

            bool publicIpLookupEnabled = publicIpLookupEnabledCheckBox.Checked;

            bool stopShortcutEnabled = stopShortcutEnabledCheckBox.Checked;
            bool screenRecordingMode = screenRecordingModeRadioButton.Checked;
            bool screenshotsMode = screenshotsModeRadioButton.Checked;


            bool webcamRepeatedPhotosMode = webcamRepeatedPhotosRadioButton.Checked;
            bool webcamVideoRecordingMode = webcamVideoRecordingRadioButton.Checked;
            bool webcamRecordingFirstMinutesMode = webcamRecordingFirstMinutesRadioButton.Checked;


            setStopShortcutButton.Enabled = stopShortcutEnabled;
            stopShortcutStatusLabel.Enabled = stopShortcutEnabled;

            approximateLocationLookupEnabledCheckBox.Enabled = publicIpLookupEnabled;

            sessionRetentionDaysLabel.Enabled = automaticSessionCleanupEnabled;
            sessionRetentionDaysNumericUpDown.Enabled = automaticSessionCleanupEnabled;
            sessionRetentionDaysUnitLabel.Enabled = automaticSessionCleanupEnabled;

            screenshotEnabledCheckBox.Enabled = screenshotsMode;
            repeatedScreenshotsEnabledCheckBox.Enabled = screenshotsMode;

            screenshotIntervalSecondsTextBox.Enabled =
                screenshotsMode && repeatedScreenshotsEnabledCheckBox.Checked;

            maxMonitoringDurationMinutesTextBox.Enabled =
                screenshotsMode && repeatedScreenshotsEnabledCheckBox.Checked;

            screenRecordingOptionsGroupBox.Enabled = screenRecordingMode;

            screenRecordingFirstMinutesTextBox.Enabled =
                screenRecordingMode && screenRecordingFirstMinutesRadioButton.Checked;

            screenRecordingIntervalEveryMinutesTextBox.Enabled =
                screenRecordingMode && screenRecordingIntervalRadioButton.Checked;

            screenRecordingIntervalDurationMinutesTextBox.Enabled =
                screenRecordingMode && screenRecordingIntervalRadioButton.Checked;

            telegramBotTokenTextBox.Enabled = telegramEnabled;
            telegramChatIdTextBox.Enabled = telegramEnabled;
            testTelegramButton.Enabled = telegramEnabled;

            sendInitialScreenshotToTelegramCheckBox.Enabled =
                telegramEnabled && screenshotEnabled;

            sendWebcamPhotoToTelegramCheckBox.Enabled =
                telegramEnabled && webcamEnabled;

            webcamDeviceComboBox.Enabled = webcamEnabled;

            webcamMonitoringModeGroupBox.Enabled = webcamEnabled;

            webcamRepeatedPhotoIntervalSecondsTextBox.Enabled =
                webcamEnabled && webcamRepeatedPhotosMode;

            webcamRecordingOptionsGroupBox.Enabled =
                webcamEnabled && webcamVideoRecordingMode;

            webcamRecordingWholeSessionRadioButton.Enabled =
                webcamEnabled && webcamVideoRecordingMode;

            webcamRecordingFirstMinutesRadioButton.Enabled =
                webcamEnabled && webcamVideoRecordingMode;

            webcamRecordingFirstMinutesTextBox.Enabled =
                webcamEnabled && webcamVideoRecordingMode && webcamRecordingFirstMinutesMode;

            webcamRecordingMaxFileSizeMBTextBox.Enabled =
                webcamEnabled && webcamVideoRecordingMode;
        }

        private void MainOption_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateControlStates();
        }

        private void openSessionsFolderButton_Click(object sender, EventArgs e)
        {
            string sessionsFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "sessions"
            );

            Directory.CreateDirectory(sessionsFolderPath);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = sessionsFolderPath,
                UseShellExecute = true
            });
        }

        private void openLogsFolderButton_Click(object sender, EventArgs e)
        {
            string sessionsFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "sessions"
            );

            Directory.CreateDirectory(sessionsFolderPath);

            string[] sessionFolders = Directory.GetDirectories(sessionsFolderPath);

            if (sessionFolders.Length == 0)
            {
                MessageBox.Show("Aucune session trouvée.");
                return;
            }

            string latestSessionFolder = sessionFolders
                .OrderByDescending(folder => Directory.GetCreationTime(folder))
                .First();

            string logsFolderPath = Path.Combine(latestSessionFolder, "logs");

            Directory.CreateDirectory(logsFolderPath);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = logsFolderPath,
                UseShellExecute = true
            });
        }

        private void openOutgoingFolderButton_Click(object sender, EventArgs e)
        {
            string outgoingFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "outgoing"
            );

            Directory.CreateDirectory(outgoingFolderPath);

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = outgoingFolderPath,
                UseShellExecute = true
            });
        }

        private void resetConfigButton_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Voulez-vous vraiment réinitialiser la configuration ?\n\nLe fichier config.json sera supprimé.\nLes sessions, screenshots, logs et photos webcam seront conservés.",
                "Réinitialiser la configuration",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result != DialogResult.Yes)
            {
                return;
            }

            StartupService startupService = new StartupService();
            startupService.SetStartWithWindows(false);

            string configFilePath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "config",
                "config.json"
            );

            if (File.Exists(configFilePath))
            {
                File.Delete(configFilePath);
            }

            MessageBox.Show(
                "Configuration réinitialisée.\n\nL'application va se fermer. Au prochain lancement, vous pourrez créer une nouvelle configuration.",
                "Configuration réinitialisée",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            Application.Exit();
        }

        private void setStopShortcutButton_Click(object sender, EventArgs e)
        {
            using StopShortcutCaptureForm captureForm = new StopShortcutCaptureForm();

            DialogResult result = captureForm.ShowDialog(this);

            if (result != DialogResult.OK)
            {
                return;
            }

            ShortcutService shortcutService = new ShortcutService();

            string protectedShortcut = shortcutService.ProtectShortcut(
                captureForm.NormalizedShortcut
            );

            stopShortcutProtected = protectedShortcut;

            stopShortcutStatusLabel.Text = "Raccourci configuré";
        }


    }
}
