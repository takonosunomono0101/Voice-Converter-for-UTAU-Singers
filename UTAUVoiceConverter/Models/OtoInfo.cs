namespace UTAUVoiceConverter.Models
{
    public class OtoInfo
    {
        public string Alias { get; set; } = "";

        public double Offset { get; set; }

        public double Consonant { get; set; }

        public double Cutoff { get; set; }

        public double Preutter { get; set; }

        public double Overlap { get; set; }
    }
}