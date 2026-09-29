using System.Diagnostics;
using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Builders;
using UTAUVoiceConverter.Services.Engine;
using UTAUVoiceConverter.Services.Engine;

namespace UTAUVoiceConverter.Services
{
    public class ResamplerService
    {
        private readonly EngineFactory engineFactory = new EngineFactory();
        private readonly EngineFactory factory = new EngineFactory();
        public bool Convert(string inputFile, string outputFile, ConvertSettings settings)
        {
            IEngine engine = factory.Create(settings.Engine);

            return engine.Convert(inputFile,outputFile, settings);
        }
    }
}