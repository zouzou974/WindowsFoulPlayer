using System;

namespace WindowsFoulPlayer.Models
{
    public class NotificationResult
    {
        public bool Success { get; set; }

        public string ChannelName { get; set; } = "";

        public string ErrorMessage { get; set; } = "";

        public DateTime SentAt { get; set; }
    }
}