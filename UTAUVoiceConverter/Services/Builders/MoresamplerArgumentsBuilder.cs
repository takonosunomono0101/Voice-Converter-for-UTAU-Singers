using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Builders
{
    public class MoresamplerArgumentsBuilder : IArgumentsBuilder
    {
        public string Build(ResamplerItem item)
        {
            return
                $"\"{item.InputFile}\" " +
                $"\"{item.OutputFile}\" " +
                $"{item.Note} " +
                $"{item.Velocity} " +
                $"\"{item.Flags}\" " +
                $"{item.Offset} " +
                $"{item.Length} " +
                $"{item.Consonant} " +
                $"{item.Cutoff} " +
                $"{item.Volume} " +
                $"{item.Modulation} " +
                $"!{item.Tempo} " +
                $"{item.PitchData}";
        }
    }
}