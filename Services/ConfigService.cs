using System;
using System.IO;
using System.Text.Json;
using EmojiServices.Models;

namespace EmojiServices.Services
{
    public class ConfigService
    {
        private const string CONFIG_FILE = "EmojiServices.json";

        public AppConfig LoadConfiguration()
        {
            try
            {
                if (File.Exists(CONFIG_FILE))
                {
                    string json = File.ReadAllText(CONFIG_FILE);
                    var config = JsonSerializer.Deserialize<AppConfig>(json);

                    if (config != null && config.AppName == "EmojiServices")
                    {
                        return config;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading configuration: {ex.Message}");
            }

            return new AppConfig();
        }

        public void SaveConfiguration(AppConfig config)
        {
            try
            {
                string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CONFIG_FILE, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving configuration: {ex.Message}");
            }
        }
    }
}