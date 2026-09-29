using UTAUVoiceConverter.Services.Builders;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Engine
{
    public class ResamplerEngine : EngineBase
    {
        protected override IArgumentsBuilder Builder => new ResamplerArgumentsBuilder();
    }
}