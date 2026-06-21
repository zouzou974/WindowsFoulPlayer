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

                httpClient.Timeout = TimeSpan.FromSeconds(20);
                httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WindowsFoulPlayer/4.0");

                string publicIp = await httpClient.GetStringAsync("https://api.ipify.org");

                return publicIp.Trim();
            }
            catch (Exception ex)
            {
                return "unavailable ";
            }
        }
    }
}