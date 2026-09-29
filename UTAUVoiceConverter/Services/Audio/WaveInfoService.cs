using NAudio.Wave;

namespace UTAUVoiceConverter.Services.Audio
{
    public class WaveInfoService
    {
        public double GetLengthMs(string filePath)
        {
            using WaveFileReader reader = new WaveFileReader(filePath);

            return reader.TotalTime.TotalMilliseconds;
        }

        public int GetSampleRate(string filePath)
        {
            using WaveFileReader reader = new WaveFileReader(filePath);

            return reader.WaveFormat.SampleRate;
        }

        public int GetChannels(string filePath)
        {
            using WaveFileReader reader = new WaveFileReader(filePath);

            return reader.WaveFormat.Channels;
        }

        public int GetBitsPerSample(string filePath)
        {
            using WaveFileReader reader = new WaveFileReader(filePath);

            return reader.WaveFormat.BitsPerSample;
        }
    }
}