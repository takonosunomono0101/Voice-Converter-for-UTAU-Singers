namespace UTAUVoiceConverter.Models
{
    public class ResamplerItem
    {
        // 入力・出力
        public string InputFile { get; set; } = "";
        public string OutputFile { get; set; } = "";

        // ノート情報
        public string Note { get; set; } = "C4";

        // パラメータ
        public int Velocity { get; set; }
        public string Flags { get; set; } = "";

        // OTO情報
        public double Offset { get; set; }
        public double Length { get; set; }
        public double Consonant { get; set; }
        public double Cutoff { get; set; }

        // その他
        public int Volume { get; set; } = 100;
        public int Modulation { get; set; } = 0;
        public int Tempo { get; set; } = 120;

        // ピッチデータ(Base64)
        public string PitchData { get; set; } = "AA==";
    }
}