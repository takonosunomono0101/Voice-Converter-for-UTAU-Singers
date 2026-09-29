using UTAUVoiceConverter.Models;

namespace UTAUVoiceConverter.Services.Interfaces
{
    public interface IArgumentsBuilder
    {
        string Build(ResamplerItem item);
    }
}