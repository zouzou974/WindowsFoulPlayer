using WindowsFoulPlayer.Models;

namespace WindowsFoulPlayer.Services
{
    public class TelegramService
    {
        public async Task<NotificationResult> SendTextMessageAsync(
            string botToken,
            string chatId,
            string message
        )
        {
            try
            {
                using HttpClient client = new HttpClient();

                client.Timeout = TimeSpan.FromSeconds(8);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsFoulPlayer/5.0");

                string url =
                    "https://api.telegram.org/bot" +
                    botToken +
                    "/sendMessage";

                var content = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("chat_id", chatId),
                new KeyValuePair<string, string>("text", message)
            });

                HttpResponseMessage response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    return new NotificationResult
                    {
                        Success = true,
                        ChannelName = "Telegram",
                        ErrorMessage = "",
                        SentAt = DateTime.Now
                    };
                }

                string errorText = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(errorText))
                {
                    errorText = "Telegram returned HTTP " + (int)response.StatusCode;
                }

                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "Telegram",
                    ErrorMessage = errorText,
                    SentAt = DateTime.Now
                };
            }
            catch (TaskCanceledException)
            {
                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "Telegram",
                    ErrorMessage = "timeout",
                    SentAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "Telegram",
                    ErrorMessage = ex.Message,
                    SentAt = DateTime.Now
                };
            }
        }

        public async Task<NotificationResult> SendPhotoAsync(
            string botToken,
            string chatId,
            string photoPath,
            string caption
        )
        {
            try
            {
                if (string.IsNullOrWhiteSpace(photoPath))
                {
                    return new NotificationResult
                    {
                        Success = false,
                        ChannelName = "TelegramPhoto",
                        ErrorMessage = "photo path is empty",
                        SentAt = DateTime.Now
                    };
                }

                if (!File.Exists(photoPath))
                {
                    return new NotificationResult
                    {
                        Success = false,
                        ChannelName = "TelegramPhoto",
                        ErrorMessage = "photo file not found",
                        SentAt = DateTime.Now
                    };
                }

                using HttpClient client = new HttpClient();

                client.Timeout = TimeSpan.FromSeconds(12);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsFoulPlayer/5.0");

                string url =
                    "https://api.telegram.org/bot" +
                    botToken +
                    "/sendPhoto";

                using MultipartFormDataContent content = new MultipartFormDataContent();

                content.Add(new StringContent(chatId), "chat_id");
                content.Add(new StringContent(caption), "caption");

                byte[] photoBytes = await File.ReadAllBytesAsync(photoPath);

                ByteArrayContent photoContent = new ByteArrayContent(photoBytes);

                content.Add(photoContent, "photo", Path.GetFileName(photoPath));

                HttpResponseMessage response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    return new NotificationResult
                    {
                        Success = true,
                        ChannelName = "TelegramPhoto",
                        ErrorMessage = "",
                        SentAt = DateTime.Now
                    };
                }

                string errorText = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrWhiteSpace(errorText))
                {
                    errorText = "Telegram returned HTTP " + (int)response.StatusCode;
                }

                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "TelegramPhoto",
                    ErrorMessage = errorText,
                    SentAt = DateTime.Now
                };
            }
            catch (TaskCanceledException)
            {
                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "TelegramPhoto",
                    ErrorMessage = "timeout",
                    SentAt = DateTime.Now
                };
            }
            catch (Exception ex)
            {
                return new NotificationResult
                {
                    Success = false,
                    ChannelName = "TelegramPhoto",
                    ErrorMessage = ex.Message,
                    SentAt = DateTime.Now
                };
            }
        }
    }
}