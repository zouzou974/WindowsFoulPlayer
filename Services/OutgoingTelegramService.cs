using System.Text.Json;
using WindowsFoulPlayer.Models;

namespace WindowsFoulPlayer.Services
{
    public class OutgoingTelegramService
    {
        public string SavePendingAlert(OutgoingTelegramAlert alert)
        {
            string pendingFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "outgoing",
                "pending"
            );

            Directory.CreateDirectory(pendingFolderPath);

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            string fileName = "telegram_alert_" + timestamp + ".json";
            string filePath = Path.Combine(pendingFolderPath, fileName);

            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(alert, options);

            File.WriteAllText(filePath, json);

            return filePath;
        }

        public async Task<int> ProcessPendingAlertsAsync(string botToken, string chatId)
        {
            string pendingFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "outgoing",
                "pending"
            );

            string sentFolderPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "WindowsFoulPlayer",
                "outgoing",
                "sent"
            );

            Directory.CreateDirectory(pendingFolderPath);
            Directory.CreateDirectory(sentFolderPath);

            string[] pendingFiles = Directory.GetFiles(pendingFolderPath, "*.json");

            int sentCount = 0;

            foreach (string pendingFile in pendingFiles)
            {
                try
                {
                    string json = File.ReadAllText(pendingFile);
                    OutgoingTelegramAlert? alert = JsonSerializer.Deserialize<OutgoingTelegramAlert>(json);

                    if (alert == null)
                    {
                        continue;
                    }

                    TelegramService telegramService = new TelegramService();

                    NotificationResult messageResult = await telegramService.SendTextMessageAsync(
                        botToken,
                    chatId,
                        alert.MessageText
                    );

                    if (!messageResult.Success)
                    {
                        alert.AttemptCount++;
                        alert.LastAttemptAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        alert.LastError = messageResult.ErrorMessage;

                        SaveUpdatedPendingFile(pendingFile, alert);
                        continue;
                    }

                    if (alert.SendScreenshot && File.Exists(alert.ScreenshotPath))
                    {
                        NotificationResult screenshotResult = await telegramService.SendPhotoAsync(
                            botToken,
                            chatId,
                            alert.ScreenshotPath,
                            "Pending screenshot sent by WindowsFoulPlayer"
                        );

                        if (!screenshotResult.Success)
                        {
                            alert.AttemptCount++;
                            alert.LastAttemptAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            alert.LastError = screenshotResult.ErrorMessage;

                            SaveUpdatedPendingFile(pendingFile, alert);
                            continue;
                        }
                    }

                    if (alert.SendWebcamPhoto && File.Exists(alert.WebcamPhotoPath))
                    {
                        NotificationResult webcamResult = await telegramService.SendPhotoAsync(
                            botToken,
                            chatId,
                            alert.WebcamPhotoPath,
                            "Pending webcam photo sent by WindowsFoulPlayer"
                        );

                        if (!webcamResult.Success)
                        {
                            alert.AttemptCount++;
                            alert.LastAttemptAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            alert.LastError = webcamResult.ErrorMessage;

                            SaveUpdatedPendingFile(pendingFile, alert);
                            continue;
                        }
                    }

                    string sentFilePath = Path.Combine(
                        sentFolderPath,
                        Path.GetFileName(pendingFile)
                    );

                    if (File.Exists(sentFilePath))
                    {
                        File.Delete(sentFilePath);
                    }

                    File.Move(pendingFile, sentFilePath);
                    sentCount++;
                }
                catch
                {
                    // If one pending alert is corrupted or locked,
                    // skip it and continue with the others.
                }
            }

            return sentCount;
        }

        private void SaveUpdatedPendingFile(string filePath, OutgoingTelegramAlert alert)
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(alert, options);
            File.WriteAllText(filePath, json);
        }
    }
}