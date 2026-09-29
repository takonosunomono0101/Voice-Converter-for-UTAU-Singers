namespace UTAUVoiceConverter.Models
{
    public class ResamplerParameters
    {
        public string Note { get; set; } = "C4";

        public int Offset { get; set; }

        public int Length { get; set; }

        public int Consonant { get; set; }

        public int Cutoff { get; set; }

        public int Volume { get; set; } = 100;

        public int Modulation { get; set; }

        public int Tempo { get; set; } = 120;

        public string Pitch { get; set; } = "AA==";
    }
}