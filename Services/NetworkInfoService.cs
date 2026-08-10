namespace WindowsFoulPlayer.Services
{
    public class NetworkInfoService
    {
        public string GetMachineName()
        {
            return Environment.MachineName;
        }

        public string GetWindowsUsername()
        {
            return Environment.UserName;
        }

        public async Task<string> GetPublicIpAsync()
        {
            try
            {
                using HttpClient httpClient = new HttpClient();

                httpClient.Timeout = TimeSpan.FromSeconds(5);
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsFoulPlayer/5.0");

                string publicIp = await httpClient.GetStringAsync("https://api.ipify.org");

                publicIp = publicIp.Trim();

                if (string.IsNullOrWhiteSpace(publicIp))
                {
                    return "unavailable";
                }

                return publicIp;
            }
            catch
            {
                return "unavailable";
            }
        }
    }
}