using System.Text.Json;
using UTAUVoiceConverter.Models;

namespace UTAUVoiceConverter.Services
{
    public class PresetService
    {
        private readonly string presetFolder;

        public PresetService()
        {
            presetFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Presets");

            Directory.CreateDirectory(presetFolder);
        }

        public List<Preset> LoadAll()
        {
            List<Preset> presets = new List<Preset>();

            foreach (string file in Directory.GetFiles(presetFolder, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file);

                    Preset? preset = JsonSerializer.Deserialize<Preset>(json);

                    if (preset != null)
                    {
                        presets.Add(preset);
                    }
                }
                catch
                {
                    // 壊れたプリセットは無視
                }
            }

            return presets;
        }

        public void Save(Preset preset)
        {
            string fileName = MakeSafeFileName(preset.Name) + ".json";

            string path = Path.Combine(presetFolder, fileName);

            string json = JsonSerializer.Serialize(preset, new JsonSerializerOptions{WriteIndented = true});

            File.WriteAllText(path, json);
        }

        public void Delete(string presetName)
        {
            string fileName = MakeSafeFileName(presetName) + ".json";

            string path = Path.Combine(presetFolder, fileName);

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }

        private string MakeSafeFileName(string name)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }

            return name;
        }
    }
}