using UTAUVoiceConverter.Services.Builders;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Engine
{
    public class TipsEngine : EngineBase
    {
        protected override IArgumentsBuilder Builder => new ExtendedResamplerArgumentsBuilder();
    }
}