using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Builders
{
    public class ResamplerArgumentsBuilder : IArgumentsBuilder
    {
        public string Build(ResamplerItem item)
        {
            return
                $"\"{item.InputFile}\" " +
                $"\"{item.OutputFile}\" " +
                $"{item.Note} " +
                $"{item.Velocity} " +
                $"\"{item.Flags}\"";
        }
    }
}