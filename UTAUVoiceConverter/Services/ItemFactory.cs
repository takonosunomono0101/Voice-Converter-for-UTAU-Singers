using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Audio;

namespace UTAUVoiceConverter.Services
{
    public class ItemFactory
    {
        private readonly WaveInfoService waveInfo = new WaveInfoService();

        public ResamplerItem Create(string inputFile, string outputFile, ConvertSettings settings)
        {
            double length = waveInfo.GetLengthMs(inputFile);

            return new ResamplerItem()
            {
                InputFile = inputFile,
                OutputFile = outputFile,

                // 今回は録音WAVをそのまま処理するため
                // 仮の音名を使用
                Note = "C4",

                Velocity = settings.Velocity,

                Flags = settings.Flags,

                Offset = 0,

                // WAVファイルそのものの長さ
                Length = length,

                Consonant = 0,

                Cutoff = 0,

                Volume = 100,

                Modulation = 0,

                Tempo = settings.Tempo,

                // 今回はピッチ変更を行わない
                PitchData = "AA=="
            };
        }
    }
}