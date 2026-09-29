using UTAUVoiceConverter.Models;

namespace UTAUVoiceConverter.Services.Engine
{
    public interface IEngine
    {
        bool Convert(string inputFile, string outputFile, ConvertSettings settings);
    }
}