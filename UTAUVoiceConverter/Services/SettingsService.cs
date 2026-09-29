using System.Text.Json;
using UTAUVoiceConverter.Models;

namespace UTAUVoiceConverter.Services
{
    public class SettingsService
    {
        private readonly string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");

        public void Save(ConvertSettings settings)
        {
            string json = JsonSerializer.Serialize(settings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(configPath, json);
        }

        public ConvertSettings Load()
        {
            if (!File.Exists(configPath))
            {
                return new ConvertSettings();
            }

            try
            {
                string json = File.ReadAllText(configPath);

                ConvertSettings? settings = JsonSerializer.Deserialize<ConvertSettings>(json);

                if (settings == null)
                {
                    return new ConvertSettings();
                }
                return settings;
            }
            catch
            {
                return new ConvertSettings();
            }
        }
    }
}