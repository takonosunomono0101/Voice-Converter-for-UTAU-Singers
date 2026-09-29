namespace UTAUVoiceConverter.Models
{
    public class Preset
    {
        public string Name { get; set; } = "";

        public EngineType Engine { get; set; }

        public string Flags { get; set; } = "";

        public int Pitch { get; set; } = 100;

        public int Velocity { get; set; } = 100;

        public int Tempo { get; set; } = 120;
    }
}