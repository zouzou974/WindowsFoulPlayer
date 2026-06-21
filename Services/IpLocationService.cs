using System.Text.Json;
using WindowsFoulPlayer.Models;

namespace WindowsFoulPlayer.Services
{
    public class IpLocationService
    {
        public async Task<IpLocationInfo> GetApproximateLocationAsync()
        {
            try
            {
                using HttpClient httpClient = new HttpClient();

                httpClient.Timeout = TimeSpan.FromSeconds(20);
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsFoulPlayer/4.0");

                string json = await httpClient.GetStringAsync(
                    "http://ip-api.com/json/?fields=status,country,regionName,city,isp,lat,lon"
                );

                using JsonDocument document = JsonDocument.Parse(json);
                JsonElement root = document.RootElement;

                string status = GetStringValue(root, "status");

                if (status != "success")
                {
                    return new IpLocationInfo
                    {
                        Status = status
                    };
                }

                return new IpLocationInfo
                {
                    Status = "success",
                    Country = GetStringValue(root, "country"),
                    Region = GetStringValue(root, "regionName"),
                    City = GetStringValue(root, "city"),
                    Isp = GetStringValue(root, "isp"),
                    Latitude = GetDoubleValue(root, "lat"),
                    Longitude = GetDoubleValue(root, "lon")
                };
            }
            catch (Exception ex)
            {
                return new IpLocationInfo
                {
                    Status = "failed"
                };
            }
        }

        private string GetStringValue(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out JsonElement value))
            {
                return "unknown";
            }

            return value.GetString() ?? "unknown";
        }

        private string GetDoubleValue(JsonElement root, string propertyName)
        {
            if (!root.TryGetProperty(propertyName, out JsonElement value))
            {
                return "unknown";
            }

            return value.ToString();
        }
    }
}