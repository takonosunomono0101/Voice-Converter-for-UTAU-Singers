using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Builders;
using UTAUVoiceConverter.Services.Engine;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services
{
    public class EngineFactory
    {
        public IEngine Create(EngineType engine)
        {
            switch (engine)
            {
                case EngineType.Resampler:
                    return new ResamplerEngine();

                case EngineType.Moresampler:
                    return new MoresamplerEngine();

                case EngineType.TnFnds:
                    return new TnFndsEngine();

                case EngineType.Fresamp11:
                case EngineType.Fresamp14:
                    return new FresampEngine();

                case EngineType.Tips:
                    return new TipsEngine();

                case EngineType.HifiSampler:
                    return new HifiSamplerEngine();

                default:
                    return new ResamplerEngine();
            }
        }
    }
}