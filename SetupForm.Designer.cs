namespace WindowsFoulPlayer_v1._0
{
    partial class SetupForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            passwordTextBox = new TextBox();
            confirmPasswordTextBox = new TextBox();
            telegramBotTokenTextBox = new TextBox();
            telegramChatIdTextBox = new TextBox();
            saveConfigButton = new Button();
            label5 = new Label();
            countdownSecondsTextBox = new TextBox();
            telegramEnabledCheckBox = new CheckBox();
            screenshotEnabledCheckBox = new CheckBox();
            testTelegramButton = new Button();
            repeatedScreenshotsEnabledCheckBox = new CheckBox();
            screenshotIntervalSecondsTextBox = new TextBox();
            label6 = new Label();
            maxMonitoringDurationMinutesTextBox = new TextBox();
            label7 = new Label();
            startWithWindowsCheckBox = new CheckBox();
            sendInitialScreenshotToTelegramCheckBox = new CheckBox();
            webcamEnabledCheckBox = new CheckBox();
            label8 = new Label();
            webcamDeviceIndexTextBox = new TextBox();
            sendWebcamPhotoToTelegramCheckBox = new CheckBox();
            webcamDeviceComboBox = new ComboBox();
            label9 = new Label();
            mainTabControl = new TabControl();
            verificationTabPage = new TabPage();
            screenshotsTabPage = new TabPage();
            webcamTabPage = new TabPage();
            telegramTabPage = new TabPage();
            systemTabPage = new TabPage();
            approximateLocationLookupEnabledCheckBox = new CheckBox();
            publicIpLookupEnabledCheckBox = new CheckBox();
            maintenanceTabPage = new TabPage();
            sessionRetentionDaysUnitLabel = new Label();
            sessionRetentionDaysNumericUpDown = new NumericUpDown();
            sessionRetentionDaysLabel = new Label();
            automaticSessionCleanupEnabledCheckBox = new CheckBox();
            resetConfigButton = new Button();
            openOutgoingFolderButton = new Button();
            openLogsFolderButton = new Button();
            openSessionsFolderButton = new Button();
            advancedTabPage = new TabPage();
            stopShortcutStatusLabel = new Label();
            setStopShortcutButton = new Button();
            stopShortcutEnabledCheckBox = new CheckBox();
            debugModeCheckBox = new CheckBox();
            mainTabControl.SuspendLayout();
            verificationTabPage.SuspendLayout();
            screenshotsTabPage.SuspendLayout();
            webcamTabPage.SuspendLayout();
            telegramTabPage.SuspendLayout();
            systemTabPage.SuspendLayout();
            maintenanceTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)sessionRetentionDaysNumericUpDown).BeginInit();
            advancedTabPage.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 21);
            label1.Name = "label1";
            label1.Size = new Size(98, 20);
            label1.TabIndex = 0;
            label1.Text = "Mot de passe";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 63);
            label2.Name = "label2";
            label2.Size = new Size(168, 20);
            label2.TabIndex = 1;
            label2.Text = "Confirmer mot de passe";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 47);
            label3.Name = "label3";
            label3.Size = new Size(141, 20);
            label3.TabIndex = 2;
            label3.Text = "Telegram Bot Token";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 87);
            label4.Name = "label4";
            label4.Size = new Size(124, 20);
            label4.TabIndex = 3;
            label4.Text = "Telegram Chat ID";
            // 
            // passwordTextBox
            // 
            passwordTextBox.Location = new Point(176, 21);
            passwordTextBox.Name = "passwordTextBox";
            passwordTextBox.PasswordChar = '*';
            passwordTextBox.Size = new Size(125, 27);
            passwordTextBox.TabIndex = 4;
            // 
            // confirmPasswordTextBox
            // 
            confirmPasswordTextBox.Location = new Point(176, 60);
            confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            confirmPasswordTextBox.PasswordChar = '*';
            confirmPasswordTextBox.Size = new Size(125, 27);
            confirmPasswordTextBox.TabIndex = 5;
            // 
            // telegramBotTokenTextBox
            // 
            telegramBotTokenTextBox.Location = new Point(189, 43);
            telegramBotTokenTextBox.Name = "telegramBotTokenTextBox";
            telegramBotTokenTextBox.Size = new Size(125, 27);
            telegramBotTokenTextBox.TabIndex = 6;
            // 
            // telegramChatIdTextBox
            // 
            telegramChatIdTextBox.Location = new Point(189, 80);
            telegramChatIdTextBox.Name = "telegramChatIdTextBox";
            telegramChatIdTextBox.Size = new Size(125, 27);
            telegramChatIdTextBox.TabIndex = 7;
            // 
            // saveConfigButton
            // 
            saveConfigButton.Location = new Point(314, 470);
            saveConfigButton.Name = "saveConfigButton";
            saveConfigButton.Size = new Size(136, 45);
            saveConfigButton.TabIndex = 8;
            saveConfigButton.Text = "Enregistrer configuration";
            saveConfigButton.UseVisualStyleBackColor = true;
            saveConfigButton.Click += saveConfigButton_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(437, 43);
            label5.Name = "label5";
            label5.Size = new Size(191, 20);
            label5.TabIndex = 9;
            label5.Text = "Durée du compte à rebours";
            // 
            // countdownSecondsTextBox
            // 
            countdownSecondsTextBox.Location = new Point(387, 36);
            countdownSecondsTextBox.Name = "countdownSecondsTextBox";
            countdownSecondsTextBox.Size = new Size(44, 27);
            countdownSecondsTextBox.TabIndex = 10;
            // 
            // telegramEnabledCheckBox
            // 
            telegramEnabledCheckBox.AutoSize = true;
            telegramEnabledCheckBox.Location = new Point(30, 20);
            telegramEnabledCheckBox.Name = "telegramEnabledCheckBox";
            telegramEnabledCheckBox.Size = new Size(143, 24);
            telegramEnabledCheckBox.TabIndex = 11;
            telegramEnabledCheckBox.Text = "Activer Telegram";
            telegramEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // screenshotEnabledCheckBox
            // 
            screenshotEnabledCheckBox.AutoSize = true;
            screenshotEnabledCheckBox.Location = new Point(30, 20);
            screenshotEnabledCheckBox.Name = "screenshotEnabledCheckBox";
            screenshotEnabledCheckBox.Size = new Size(171, 24);
            screenshotEnabledCheckBox.TabIndex = 12;
            screenshotEnabledCheckBox.Tag = "";
            screenshotEnabledCheckBox.Text = "Activer capture écran";
            screenshotEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // testTelegramButton
            // 
            testTelegramButton.Location = new Point(30, 130);
            testTelegramButton.Name = "testTelegramButton";
            testTelegramButton.Size = new Size(94, 29);
            testTelegramButton.TabIndex = 14;
            testTelegramButton.Text = "Tester Telegram";
            testTelegramButton.UseVisualStyleBackColor = true;
            testTelegramButton.Click += testTelegramButton_Click;
            // 
            // repeatedScreenshotsEnabledCheckBox
            // 
            repeatedScreenshotsEnabledCheckBox.AutoSize = true;
            repeatedScreenshotsEnabledCheckBox.Location = new Point(30, 109);
            repeatedScreenshotsEnabledCheckBox.Name = "repeatedScreenshotsEnabledCheckBox";
            repeatedScreenshotsEnabledCheckBox.Size = new Size(220, 24);
            repeatedScreenshotsEnabledCheckBox.TabIndex = 15;
            repeatedScreenshotsEnabledCheckBox.Text = "Activer les captures répétées";
            repeatedScreenshotsEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // screenshotIntervalSecondsTextBox
            // 
            screenshotIntervalSecondsTextBox.Location = new Point(30, 139);
            screenshotIntervalSecondsTextBox.Name = "screenshotIntervalSecondsTextBox";
            screenshotIntervalSecondsTextBox.Size = new Size(44, 27);
            screenshotIntervalSecondsTextBox.TabIndex = 16;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(92, 139);
            label6.Name = "label6";
            label6.Size = new Size(205, 20);
            label6.TabIndex = 17;
            label6.Text = "Intervalle captures (secondes)";
            // 
            // maxMonitoringDurationMinutesTextBox
            // 
            maxMonitoringDurationMinutesTextBox.Location = new Point(30, 177);
            maxMonitoringDurationMinutesTextBox.Name = "maxMonitoringDurationMinutesTextBox";
            maxMonitoringDurationMinutesTextBox.Size = new Size(46, 27);
            maxMonitoringDurationMinutesTextBox.TabIndex = 18;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(92, 184);
            label7.Name = "label7";
            label7.Size = new Size(228, 20);
            label7.TabIndex = 19;
            label7.Text = "Durée max surveillance (minutes)";
            // 
            // startWithWindowsCheckBox
            // 
            startWithWindowsCheckBox.AutoSize = true;
            startWithWindowsCheckBox.Location = new Point(35, 83);
            startWithWindowsCheckBox.Name = "startWithWindowsCheckBox";
            startWithWindowsCheckBox.Size = new Size(236, 24);
            startWithWindowsCheckBox.TabIndex = 21;
            startWithWindowsCheckBox.Text = "Lancer au démarrage Windows";
            startWithWindowsCheckBox.UseVisualStyleBackColor = true;
            // 
            // sendInitialScreenshotToTelegramCheckBox
            // 
            sendInitialScreenshotToTelegramCheckBox.AutoSize = true;
            sendInitialScreenshotToTelegramCheckBox.Location = new Point(30, 231);
            sendInitialScreenshotToTelegramCheckBox.Name = "sendInitialScreenshotToTelegramCheckBox";
            sendInitialScreenshotToTelegramCheckBox.Size = new Size(303, 24);
            sendInitialScreenshotToTelegramCheckBox.TabIndex = 22;
            sendInitialScreenshotToTelegramCheckBox.Text = "Envoyer le screenshot initial sur Telegram";
            sendInitialScreenshotToTelegramCheckBox.UseVisualStyleBackColor = true;
            // 
            // webcamEnabledCheckBox
            // 
            webcamEnabledCheckBox.AutoSize = true;
            webcamEnabledCheckBox.Location = new Point(26, 27);
            webcamEnabledCheckBox.Name = "webcamEnabledCheckBox";
            webcamEnabledCheckBox.Size = new Size(246, 24);
            webcamEnabledCheckBox.TabIndex = 23;
            webcamEnabledCheckBox.Text = "Activer la photo webcam initiale";
            webcamEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(267, 73);
            label8.Name = "label8";
            label8.Size = new Size(105, 20);
            label8.TabIndex = 24;
            label8.Text = "Index webcam";
            label8.Visible = false;
            // 
            // webcamDeviceIndexTextBox
            // 
            webcamDeviceIndexTextBox.Location = new Point(378, 66);
            webcamDeviceIndexTextBox.Name = "webcamDeviceIndexTextBox";
            webcamDeviceIndexTextBox.Size = new Size(27, 27);
            webcamDeviceIndexTextBox.TabIndex = 25;
            webcamDeviceIndexTextBox.Visible = false;
            // 
            // sendWebcamPhotoToTelegramCheckBox
            // 
            sendWebcamPhotoToTelegramCheckBox.AutoSize = true;
            sendWebcamPhotoToTelegramCheckBox.Location = new Point(30, 192);
            sendWebcamPhotoToTelegramCheckBox.Name = "sendWebcamPhotoToTelegramCheckBox";
            sendWebcamPhotoToTelegramCheckBox.Size = new Size(292, 24);
            sendWebcamPhotoToTelegramCheckBox.TabIndex = 26;
            sendWebcamPhotoToTelegramCheckBox.Text = "Envoyer la photo webcam sur Telegram";
            sendWebcamPhotoToTelegramCheckBox.UseVisualStyleBackColor = true;
            // 
            // webcamDeviceComboBox
            // 
            webcamDeviceComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            webcamDeviceComboBox.FormattingEnabled = true;
            webcamDeviceComboBox.Location = new Point(101, 65);
            webcamDeviceComboBox.Name = "webcamDeviceComboBox";
            webcamDeviceComboBox.Size = new Size(151, 28);
            webcamDeviceComboBox.TabIndex = 27;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(27, 68);
            label9.Name = "label9";
            label9.Size = new Size(67, 20);
            label9.TabIndex = 28;
            label9.Text = "Webcam";
            // 
            // mainTabControl
            // 
            mainTabControl.Controls.Add(verificationTabPage);
            mainTabControl.Controls.Add(screenshotsTabPage);
            mainTabControl.Controls.Add(webcamTabPage);
            mainTabControl.Controls.Add(telegramTabPage);
            mainTabControl.Controls.Add(systemTabPage);
            mainTabControl.Controls.Add(maintenanceTabPage);
            mainTabControl.Controls.Add(advancedTabPage);
            mainTabControl.Dock = DockStyle.Top;
            mainTabControl.Location = new Point(0, 0);
            mainTabControl.Name = "mainTabControl";
            mainTabControl.SelectedIndex = 0;
            mainTabControl.Size = new Size(820, 468);
            mainTabControl.TabIndex = 29;
            // 
            // verificationTabPage
            // 
            verificationTabPage.Controls.Add(confirmPasswordTextBox);
            verificationTabPage.Controls.Add(label1);
            verificationTabPage.Controls.Add(label2);
            verificationTabPage.Controls.Add(passwordTextBox);
            verificationTabPage.Controls.Add(countdownSecondsTextBox);
            verificationTabPage.Controls.Add(label5);
            verificationTabPage.Location = new Point(4, 29);
            verificationTabPage.Name = "verificationTabPage";
            verificationTabPage.Padding = new Padding(3);
            verificationTabPage.Size = new Size(812, 435);
            verificationTabPage.TabIndex = 0;
            verificationTabPage.Text = "Vérification";
            verificationTabPage.UseVisualStyleBackColor = true;
            // 
            // screenshotsTabPage
            // 
            screenshotsTabPage.Controls.Add(label6);
            screenshotsTabPage.Controls.Add(screenshotEnabledCheckBox);
            screenshotsTabPage.Controls.Add(repeatedScreenshotsEnabledCheckBox);
            screenshotsTabPage.Controls.Add(screenshotIntervalSecondsTextBox);
            screenshotsTabPage.Controls.Add(label7);
            screenshotsTabPage.Controls.Add(maxMonitoringDurationMinutesTextBox);
            screenshotsTabPage.Location = new Point(4, 29);
            screenshotsTabPage.Name = "screenshotsTabPage";
            screenshotsTabPage.Padding = new Padding(3);
            screenshotsTabPage.Size = new Size(812, 435);
            screenshotsTabPage.TabIndex = 1;
            screenshotsTabPage.Text = "Captures écran";
            screenshotsTabPage.UseVisualStyleBackColor = true;
            // 
            // webcamTabPage
            // 
            webcamTabPage.Controls.Add(webcamDeviceComboBox);
            webcamTabPage.Controls.Add(label9);
            webcamTabPage.Controls.Add(webcamEnabledCheckBox);
            webcamTabPage.Controls.Add(label8);
            webcamTabPage.Controls.Add(webcamDeviceIndexTextBox);
            webcamTabPage.Location = new Point(4, 29);
            webcamTabPage.Name = "webcamTabPage";
            webcamTabPage.Padding = new Padding(3);
            webcamTabPage.Size = new Size(812, 435);
            webcamTabPage.TabIndex = 2;
            webcamTabPage.Text = "Webcam";
            webcamTabPage.UseVisualStyleBackColor = true;
            // 
            // telegramTabPage
            // 
            telegramTabPage.Controls.Add(sendInitialScreenshotToTelegramCheckBox);
            telegramTabPage.Controls.Add(sendWebcamPhotoToTelegramCheckBox);
            telegramTabPage.Controls.Add(label3);
            telegramTabPage.Controls.Add(label4);
            telegramTabPage.Controls.Add(telegramBotTokenTextBox);
            telegramTabPage.Controls.Add(telegramChatIdTextBox);
            telegramTabPage.Controls.Add(testTelegramButton);
            telegramTabPage.Controls.Add(telegramEnabledCheckBox);
            telegramTabPage.Location = new Point(4, 29);
            telegramTabPage.Name = "telegramTabPage";
            telegramTabPage.Padding = new Padding(3);
            telegramTabPage.Size = new Size(812, 435);
            telegramTabPage.TabIndex = 3;
            telegramTabPage.Text = "Telegram";
            telegramTabPage.UseVisualStyleBackColor = true;
            // 
            // systemTabPage
            // 
            systemTabPage.Controls.Add(approximateLocationLookupEnabledCheckBox);
            systemTabPage.Controls.Add(publicIpLookupEnabledCheckBox);
            systemTabPage.Controls.Add(startWithWindowsCheckBox);
            systemTabPage.Location = new Point(4, 29);
            systemTabPage.Name = "systemTabPage";
            systemTabPage.Padding = new Padding(3);
            systemTabPage.Size = new Size(812, 435);
            systemTabPage.TabIndex = 4;
            systemTabPage.Text = "Système";
            systemTabPage.UseVisualStyleBackColor = true;
            // 
            // approximateLocationLookupEnabledCheckBox
            // 
            approximateLocationLookupEnabledCheckBox.AutoSize = true;
            approximateLocationLookupEnabledCheckBox.Checked = true;
            approximateLocationLookupEnabledCheckBox.CheckState = CheckState.Checked;
            approximateLocationLookupEnabledCheckBox.Location = new Point(35, 138);
            approximateLocationLookupEnabledCheckBox.Name = "approximateLocationLookupEnabledCheckBox";
            approximateLocationLookupEnabledCheckBox.Size = new Size(315, 24);
            approximateLocationLookupEnabledCheckBox.TabIndex = 22;
            approximateLocationLookupEnabledCheckBox.Text = "Activer la localisation approximative par IP";
            approximateLocationLookupEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // publicIpLookupEnabledCheckBox
            // 
            publicIpLookupEnabledCheckBox.AutoSize = true;
            publicIpLookupEnabledCheckBox.Checked = true;
            publicIpLookupEnabledCheckBox.CheckState = CheckState.Checked;
            publicIpLookupEnabledCheckBox.Location = new Point(35, 32);
            publicIpLookupEnabledCheckBox.Name = "publicIpLookupEnabledCheckBox";
            publicIpLookupEnabledCheckBox.Size = new Size(244, 24);
            publicIpLookupEnabledCheckBox.TabIndex = 14;
            publicIpLookupEnabledCheckBox.Text = "Activer récupération IP publique";
            publicIpLookupEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // maintenanceTabPage
            // 
            maintenanceTabPage.Controls.Add(sessionRetentionDaysUnitLabel);
            maintenanceTabPage.Controls.Add(sessionRetentionDaysNumericUpDown);
            maintenanceTabPage.Controls.Add(sessionRetentionDaysLabel);
            maintenanceTabPage.Controls.Add(automaticSessionCleanupEnabledCheckBox);
            maintenanceTabPage.Controls.Add(resetConfigButton);
            maintenanceTabPage.Controls.Add(openOutgoingFolderButton);
            maintenanceTabPage.Controls.Add(openLogsFolderButton);
            maintenanceTabPage.Controls.Add(openSessionsFolderButton);
            maintenanceTabPage.Location = new Point(4, 29);
            maintenanceTabPage.Name = "maintenanceTabPage";
            maintenanceTabPage.Padding = new Padding(3);
            maintenanceTabPage.Size = new Size(812, 435);
            maintenanceTabPage.TabIndex = 5;
            maintenanceTabPage.Text = "Maintenance";
            maintenanceTabPage.UseVisualStyleBackColor = true;
            // 
            // sessionRetentionDaysUnitLabel
            // 
            sessionRetentionDaysUnitLabel.AutoSize = true;
            sessionRetentionDaysUnitLabel.Location = new Point(312, 287);
            sessionRetentionDaysUnitLabel.Name = "sessionRetentionDaysUnitLabel";
            sessionRetentionDaysUnitLabel.Size = new Size(41, 20);
            sessionRetentionDaysUnitLabel.TabIndex = 8;
            sessionRetentionDaysUnitLabel.Text = "jours";
            // 
            // sessionRetentionDaysNumericUpDown
            // 
            sessionRetentionDaysNumericUpDown.Location = new Point(258, 285);
            sessionRetentionDaysNumericUpDown.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            sessionRetentionDaysNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            sessionRetentionDaysNumericUpDown.Name = "sessionRetentionDaysNumericUpDown";
            sessionRetentionDaysNumericUpDown.Size = new Size(48, 27);
            sessionRetentionDaysNumericUpDown.TabIndex = 7;
            sessionRetentionDaysNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // sessionRetentionDaysLabel
            // 
            sessionRetentionDaysLabel.AutoSize = true;
            sessionRetentionDaysLabel.Location = new Point(33, 287);
            sessionRetentionDaysLabel.Name = "sessionRetentionDaysLabel";
            sessionRetentionDaysLabel.Size = new Size(219, 20);
            sessionRetentionDaysLabel.TabIndex = 5;
            sessionRetentionDaysLabel.Text = "Conserver les sessions pendant :";
            // 
            // automaticSessionCleanupEnabledCheckBox
            // 
            automaticSessionCleanupEnabledCheckBox.AutoSize = true;
            automaticSessionCleanupEnabledCheckBox.Location = new Point(33, 246);
            automaticSessionCleanupEnabledCheckBox.Name = "automaticSessionCleanupEnabledCheckBox";
            automaticSessionCleanupEnabledCheckBox.Size = new Size(406, 24);
            automaticSessionCleanupEnabledCheckBox.TabIndex = 4;
            automaticSessionCleanupEnabledCheckBox.Text = "Activer le nettoyage automatique des anciennes sessions";
            automaticSessionCleanupEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // resetConfigButton
            // 
            resetConfigButton.Location = new Point(33, 363);
            resetConfigButton.Name = "resetConfigButton";
            resetConfigButton.Size = new Size(312, 29);
            resetConfigButton.TabIndex = 3;
            resetConfigButton.Text = "Réinitialiser la configuration";
            resetConfigButton.UseVisualStyleBackColor = true;
            resetConfigButton.Click += resetConfigButton_Click;
            // 
            // openOutgoingFolderButton
            // 
            openOutgoingFolderButton.Location = new Point(33, 174);
            openOutgoingFolderButton.Name = "openOutgoingFolderButton";
            openOutgoingFolderButton.Size = new Size(312, 29);
            openOutgoingFolderButton.TabIndex = 2;
            openOutgoingFolderButton.Text = "Ouvrir le dossier outgoing";
            openOutgoingFolderButton.UseVisualStyleBackColor = true;
            openOutgoingFolderButton.Click += openOutgoingFolderButton_Click;
            // 
            // openLogsFolderButton
            // 
            openLogsFolderButton.Location = new Point(33, 107);
            openLogsFolderButton.Name = "openLogsFolderButton";
            openLogsFolderButton.Size = new Size(312, 29);
            openLogsFolderButton.TabIndex = 1;
            openLogsFolderButton.Text = "Ouvrir le dossier des logs";
            openLogsFolderButton.UseVisualStyleBackColor = true;
            openLogsFolderButton.Click += openLogsFolderButton_Click;
            // 
            // openSessionsFolderButton
            // 
            openSessionsFolderButton.Location = new Point(33, 39);
            openSessionsFolderButton.Name = "openSessionsFolderButton";
            openSessionsFolderButton.Size = new Size(312, 29);
            openSessionsFolderButton.TabIndex = 0;
            openSessionsFolderButton.Text = "Ouvrir le dossier des sessions";
            openSessionsFolderButton.UseVisualStyleBackColor = true;
            openSessionsFolderButton.Click += openSessionsFolderButton_Click;
            // 
            // advancedTabPage
            // 
            advancedTabPage.Controls.Add(stopShortcutStatusLabel);
            advancedTabPage.Controls.Add(setStopShortcutButton);
            advancedTabPage.Controls.Add(stopShortcutEnabledCheckBox);
            advancedTabPage.Controls.Add(debugModeCheckBox);
            advancedTabPage.Location = new Point(4, 29);
            advancedTabPage.Name = "advancedTabPage";
            advancedTabPage.Padding = new Padding(3);
            advancedTabPage.Size = new Size(812, 435);
            advancedTabPage.TabIndex = 6;
            advancedTabPage.Text = "Avancé";
            advancedTabPage.UseVisualStyleBackColor = true;
            // 
            // stopShortcutStatusLabel
            // 
            stopShortcutStatusLabel.AutoSize = true;
            stopShortcutStatusLabel.Location = new Point(18, 170);
            stopShortcutStatusLabel.Name = "stopShortcutStatusLabel";
            stopShortcutStatusLabel.Size = new Size(181, 20);
            stopShortcutStatusLabel.TabIndex = 24;
            stopShortcutStatusLabel.Text = "Aucun raccourci configuré";
            // 
            // setStopShortcutButton
            // 
            setStopShortcutButton.Location = new Point(17, 125);
            setStopShortcutButton.Name = "setStopShortcutButton";
            setStopShortcutButton.Size = new Size(225, 29);
            setStopShortcutButton.TabIndex = 23;
            setStopShortcutButton.Text = "Définir le raccourci d’arrêt";
            setStopShortcutButton.UseVisualStyleBackColor = true;
            setStopShortcutButton.Click += setStopShortcutButton_Click;
            // 
            // stopShortcutEnabledCheckBox
            // 
            stopShortcutEnabledCheckBox.AutoSize = true;
            stopShortcutEnabledCheckBox.Location = new Point(17, 68);
            stopShortcutEnabledCheckBox.Name = "stopShortcutEnabledCheckBox";
            stopShortcutEnabledCheckBox.Size = new Size(247, 24);
            stopShortcutEnabledCheckBox.TabIndex = 22;
            stopShortcutEnabledCheckBox.Text = "Activer le raccourci secret d’arrêt";
            stopShortcutEnabledCheckBox.UseVisualStyleBackColor = true;
            // 
            // debugModeCheckBox
            // 
            debugModeCheckBox.AutoSize = true;
            debugModeCheckBox.Location = new Point(18, 20);
            debugModeCheckBox.Name = "debugModeCheckBox";
            debugModeCheckBox.Size = new Size(117, 24);
            debugModeCheckBox.TabIndex = 21;
            debugModeCheckBox.Text = "Mode debug";
            debugModeCheckBox.UseVisualStyleBackColor = true;
            // 
            // SetupForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(820, 535);
            Controls.Add(mainTabControl);
            Controls.Add(saveConfigButton);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SetupForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WindowsFoulPlayer Setup";
            mainTabControl.ResumeLayout(false);
            verificationTabPage.ResumeLayout(false);
            verificationTabPage.PerformLayout();
            screenshotsTabPage.ResumeLayout(false);
            screenshotsTabPage.PerformLayout();
            webcamTabPage.ResumeLayout(false);
            webcamTabPage.PerformLayout();
            telegramTabPage.ResumeLayout(false);
            telegramTabPage.PerformLayout();
            systemTabPage.ResumeLayout(false);
            systemTabPage.PerformLayout();
            maintenanceTabPage.ResumeLayout(false);
            maintenanceTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)sessionRetentionDaysNumericUpDown).EndInit();
            advancedTabPage.ResumeLayout(false);
            advancedTabPage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox passwordTextBox;
        private TextBox confirmPasswordTextBox;
        private TextBox telegramBotTokenTextBox;
        private TextBox telegramChatIdTextBox;
        private Button saveConfigButton;
        private Label label5;
        private TextBox countdownSecondsTextBox;
        private CheckBox telegramEnabledCheckBox;
        private CheckBox screenshotEnabledCheckBox;
        private Button testTelegramButton;
        private CheckBox repeatedScreenshotsEnabledCheckBox;
        private TextBox screenshotIntervalSecondsTextBox;
        private Label label6;
        private TextBox maxMonitoringDurationMinutesTextBox;
        private Label label7;
        private CheckBox startWithWindowsCheckBox;
        private CheckBox sendInitialScreenshotToTelegramCheckBox;
        private CheckBox webcamEnabledCheckBox;
        private Label label8;
        private TextBox webcamDeviceIndexTextBox;
        private CheckBox sendWebcamPhotoToTelegramCheckBox;
        private ComboBox webcamDeviceComboBox;
        private Label label9;
        private TabControl mainTabControl;
        private TabPage verificationTabPage;
        private TabPage screenshotsTabPage;
        private TabPage webcamTabPage;
        private TabPage telegramTabPage;
        private TabPage systemTabPage;
        private TabPage maintenanceTabPage;
        private TabPage advancedTabPage;
        private CheckBox publicIpLookupEnabledCheckBox;
        private CheckBox debugModeCheckBox;
        private Button openSessionsFolderButton;
        private Button openLogsFolderButton;
        private Button openOutgoingFolderButton;
        private Button resetConfigButton;
        private CheckBox automaticSessionCleanupEnabledCheckBox;
        private Label sessionRetentionDaysLabel;
        private NumericUpDown sessionRetentionDaysNumericUpDown;
        private Label sessionRetentionDaysUnitLabel;
        private CheckBox approximateLocationLookupEnabledCheckBox;
        private CheckBox stopShortcutEnabledCheckBox;
        private Button setStopShortcutButton;
        private Label stopShortcutStatusLabel;
    }
}