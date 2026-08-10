namespace WindowsFoulPlayer.Services
{
    public class LogService
    {
        private string GetTimestamp()
        {
            return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }
        public void AppendMonitoringEndedAutomaticallyAfterScreenRecordingLog(string logFilePath)
        {
            AppendLine(
                logFilePath,
                "Monitoring ended automatically after screen recording."
            );
        }

        private void AppendLine(string logFilePath, string message)
        {
            if (string.IsNullOrWhiteSpace(logFilePath))
            {
                return;
            }

            File.AppendAllText(
                logFilePath,
                "[" + GetTimestamp() + "] " + message + Environment.NewLine
            );
        }

        public string CreateInitialSessionLog(
            string sessionFolderPath,
            string cause,
            string machineName,
            string windowsUsername
        )
        {
            string logsFolderPath = Path.Combine(sessionFolderPath, "logs");
            string screenshotsFolderPath = Path.Combine(sessionFolderPath, "screenshots");
            string webcamFolderPath = Path.Combine(sessionFolderPath, "webcam");

            Directory.CreateDirectory(logsFolderPath);

            string logFilePath = Path.Combine(
                logsFolderPath,
                "session_log.txt"
            );

            string logContent =
                "WindowsFoulPlayer session log" + Environment.NewLine +
                "=============================" + Environment.NewLine +
                "Protocol started at: " + GetTimestamp() + Environment.NewLine +
                "Cause: " + cause + Environment.NewLine +
                "Machine: " + machineName + Environment.NewLine +
                "Windows user: " + windowsUsername + Environment.NewLine +
                "Session folder: " + sessionFolderPath + Environment.NewLine +
                "Logs folder: " + logsFolderPath + Environment.NewLine +
                "Screenshots folder: " + screenshotsFolderPath + Environment.NewLine +
                "Webcam folder: " + webcamFolderPath + Environment.NewLine +
                "Status: protocol started" + Environment.NewLine +
                Environment.NewLine;

            File.WriteAllText(logFilePath, logContent);

            return logFilePath;
        }

        public void AppendInitialScreenshotLog(string logFilePath, string screenshotPath)
        {
            AppendLine(logFilePath, "Initial screenshot: " + screenshotPath);
        }

        public void AppendWebcamPhotoLog(string logFilePath, string webcamPhotoPath)
        {
            AppendLine(logFilePath, "Webcam photo: " + webcamPhotoPath);
        }

        public void AppendNetworkInfoLog(
            string logFilePath,
            string publicIp,
            string approximateLocation
        )
        {
            AppendLine(logFilePath, "Public IP: " + publicIp);
            AppendLine(logFilePath, "Approx location: " + approximateLocation);
        }

        public void AppendTelegramStatusLog(
            string logFilePath,
            string telegramStatus,
            string screenshotTelegramStatus,
            string webcamTelegramStatus
        )
        {
            AppendLine(logFilePath, "Telegram message: " + telegramStatus);
            AppendLine(logFilePath, "Telegram screenshot: " + screenshotTelegramStatus);
            AppendLine(logFilePath, "Telegram webcam photo: " + webcamTelegramStatus);
        }

        public void AppendMonitoringStartedLog(
    string logFilePath,
    int intervalSeconds,
    int maxDurationMinutes
)
        {
            AppendLine(logFilePath, "Monitoring started");
            AppendLine(logFilePath, "Repeated screenshots enabled: true");
            AppendLine(logFilePath, "Repeated screenshot interval seconds: " + intervalSeconds);
            AppendLine(logFilePath, "Max monitoring duration minutes: " + maxDurationMinutes);
        }

        public void AppendRepeatedScreenshotLog(string logFilePath, string screenshotPath)
        {
            AppendLine(logFilePath, "Repeated screenshot saved: " + screenshotPath);
        }

        public void AppendMonitoringEndedLog(string logFilePath, TimeSpan elapsedTime)
        {
            AppendLine(
                logFilePath,
                "Monitoring session ended after " +
                Math.Round(elapsedTime.TotalMinutes, 2) +
                " minute(s)."
            );
        }

        public void AppendManualStopLog(string logFilePath)
        {
            AppendLine(logFilePath, "Monitoring stopped manually by user.");
        }

        // Legacy method kept only to avoid breaking old calls.
        // It should no longer be used by the V4 progressive log system.
        // If it is accidentally called, it appends instead of overwriting the log.
        public string CreateSessionLog(
            string sessionFolderPath,
            string triggerCause,
            string screenshotPath,
            string machineName,
            string windowsUsername,
            string publicIp,
            string telegramStatus,
            bool screenshotEnabled,
            bool telegramEnabled,
            bool publicIpLookupEnabled,
            bool webcamEnabled,
            int webcamDeviceIndex,
            string webcamPhotoPath,
            string approximateLocation
        )
        {
            string logsFolderPath = Path.Combine(sessionFolderPath, "logs");

            Directory.CreateDirectory(logsFolderPath);

            string logFilePath = Path.Combine(
                logsFolderPath,
                "session_log.txt"
            );

            if (!File.Exists(logFilePath))
            {
                File.WriteAllText(
                    logFilePath,
                    "WindowsFoulPlayer session log" + Environment.NewLine +
                    "=============================" + Environment.NewLine +
                    Environment.NewLine
                );
            }

            File.AppendAllText(
                logFilePath,
                Environment.NewLine +
                "[" + GetTimestamp() + "] Legacy final session summary" + Environment.NewLine +
                "Trigger cause: " + triggerCause + Environment.NewLine +
                "Screenshot enabled: " + screenshotEnabled + Environment.NewLine +
                "Telegram enabled: " + telegramEnabled + Environment.NewLine +
                "Public IP lookup enabled: " + publicIpLookupEnabled + Environment.NewLine +
                "Machine name: " + machineName + Environment.NewLine +
                "Windows user: " + windowsUsername + Environment.NewLine +
                "Public IP: " + publicIp + Environment.NewLine +
                "Approx location: " + approximateLocation + Environment.NewLine +
                "Screenshot path: " + screenshotPath + Environment.NewLine +
                "Telegram status: " + telegramStatus + Environment.NewLine +
                "Session folder: " + sessionFolderPath + Environment.NewLine +
                "Webcam enabled: " + webcamEnabled + Environment.NewLine +
                "Webcam device index: " + webcamDeviceIndex + Environment.NewLine +
                "Webcam photo path: " + webcamPhotoPath + Environment.NewLine
            );

            return logFilePath;
        }

        public void AppendScreenRecordingFolderLog(string logFilePath, string screenRecordingFolderPath)
        {
            AppendLine(
                logFilePath,
                "Screen recording folder: " + screenRecordingFolderPath
            );
        }

        public void AppendScreenRecordingStartedLog(string logFilePath, string videoFilePath)
        {
            AppendLine(
                logFilePath,
                "Screen recording started: " + videoFilePath
            );
        }

        public void AppendScreenRecordingStoppedLog(string logFilePath, string reason)
        {
            AppendLine(
                logFilePath,
                "Screen recording stopped: " + reason
            );
        }

        public void AppendScreenRecordingFileSizeLimitLog(string logFilePath, int maxFileSizeMB)
        {
            AppendLine(
                logFilePath,
                "Screen recording stopped because file size limit was reached: " + maxFileSizeMB + " MB"
            );
        }

        public void AppendWebcamRepeatedPhotoLog(string logFilePath, string webcamPhotoPath)
        {
            AppendLine(
                logFilePath,
                "Repeated webcam photo: " + webcamPhotoPath
            );
        }

        public void AppendWebcamRepeatedPhotoMonitoringStartedLog(string logFilePath, int intervalSeconds)
        {
            AppendLine(
                logFilePath,
                "Repeated webcam photos started. Interval seconds: " + intervalSeconds
            );
        }

        public void AppendWebcamRecordingFolderLog(string logFilePath, string webcamRecordingFolderPath)
        {
            AppendLine(
                logFilePath,
                "Webcam recording folder: " + webcamRecordingFolderPath
            );
        }

        public void AppendWebcamRecordingStartedLog(string logFilePath, string videoFilePath)
        {
            AppendLine(
                logFilePath,
                "Webcam recording started: " + videoFilePath
            );
        }

        public void AppendWebcamRecordingStoppedLog(string logFilePath, string reason)
        {
            AppendLine(
                logFilePath,
                "Webcam recording stopped: " + reason
            );
        }

        public void AppendWebcamRecordingFileSizeLimitLog(string logFilePath, int maxFileSizeMB)
        {
            AppendLine(
                logFilePath,
                "Webcam recording stopped because file size limit was reached: " + maxFileSizeMB + " MB"
            );
        }

        public void AppendWebcamMonitoringModeLog(string logFilePath, string webcamMonitoringMode)
        {
            AppendLine(logFilePath, "Webcam monitoring mode: " + webcamMonitoringMode);
        }

        public void AppendWebcamRepeatedPhotoIntervalLog(string logFilePath, int intervalSeconds)
        {
            AppendLine(logFilePath, "Webcam repeated photo interval: " + intervalSeconds + " second(s)");
        }

        public void AppendWebcamRecordingDurationModeLog(string logFilePath, string durationMode)
        {
            AppendLine(logFilePath, "Webcam recording duration mode: " + durationMode);
        }
    }
}