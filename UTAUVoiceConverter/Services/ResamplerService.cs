using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Engine;

namespace UTAUVoiceConverter.Services
{
    public class ResamplerService
    {
        private readonly EngineFactory engineFactory = new EngineFactory();
        public bool Convert(string inputFile, string outputFile, ConvertSettings settings)
        {
            IEngine engine = engineFactory.Create(settings.Engine);

            return engine.Convert(inputFile, outputFile, settings);
        }
    }
}