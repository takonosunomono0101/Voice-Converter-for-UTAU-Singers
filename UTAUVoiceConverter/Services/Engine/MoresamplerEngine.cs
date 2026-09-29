using UTAUVoiceConverter.Services.Builders;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Engine
{
    public class MoresamplerEngine : EngineBase
    {
        protected override IArgumentsBuilder Builder => new MoresamplerArgumentsBuilder();
    }
}