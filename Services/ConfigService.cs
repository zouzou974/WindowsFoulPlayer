using System.Text.Json;
using WindowsFoulPlayer.Models;

namespace WindowsFoulPlayer.Services
{
    public class ConfigService
    {
        private readonly string configFolderPath;
        private readonly string configFilePath;

        public ConfigService()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            configFolderPath = Path.Combine(appDataPath, "WindowsFoulPlayer", "config");
            configFilePath = Path.Combine(configFolderPath, "config.json");
        }

        public bool ConfigExists()
        {
            return File.Exists(configFilePath);
        }

        public void SaveConfig(AppConfig config)
        {
            Directory.CreateDirectory(configFolderPath);

            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(configFilePath, json);
        }

        public AppConfig LoadConfig()
        {
            try
            {
                string json = File.ReadAllText(configFilePath);

                AppConfig? config = JsonSerializer.Deserialize<AppConfig>(json);

                if (config == null)
                {
                    throw new Exception("Configuration file is empty or invalid.");
                }

                return config;
            }
            catch
            {
                BackupCorruptedConfig();

                throw;
            }
        }

        private void BackupCorruptedConfig()
        {
            if (!File.Exists(configFilePath))
            {
                return;
            }

            string timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

            string corruptedFilePath = Path.Combine(
                Path.GetDirectoryName(configFilePath)!,
                "config_corrupted_" + timestamp + ".json"
            );

            File.Move(configFilePath, corruptedFilePath);
        }
    }
}