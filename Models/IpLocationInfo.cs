namespace WindowsFoulPlayer.Models
{
    public class IpLocationInfo
    {
        public string Status { get; set; } = "unknown";
        public string Country { get; set; } = "unknown";
        public string Region { get; set; } = "unknown";
        public string City { get; set; } = "unknown";
        public string Isp { get; set; } = "unknown";
        public string Latitude { get; set; } = "unknown";
        public string Longitude { get; set; } = "unknown";

        public string GetDisplayText()
        {
            if (Status != "success")
            {
                return "unavailable - " + Status;
            }

            return City + ", " + Region + ", " + Country +
                   " | ISP: " + Isp +
                   " | Coordinates: " + Latitude + ", " + Longitude +
                   " | Accuracy: IP-based, approximate";
        }
    }
}