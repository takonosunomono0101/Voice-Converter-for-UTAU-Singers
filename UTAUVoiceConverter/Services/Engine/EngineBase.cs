using System.Diagnostics;
using UTAUVoiceConverter.Models;
using UTAUVoiceConverter.Services;
using UTAUVoiceConverter.Services.Interfaces;

namespace UTAUVoiceConverter.Services.Engine
{
    public abstract class EngineBase : IEngine
    {
        protected abstract IArgumentsBuilder Builder { get; }

        protected virtual void BeforeConvert(string inputFile, string outputFile, ConvertSettings settings)
        {
        }

        protected virtual void AfterConvert(string inputFile, string outputFile, ConvertSettings settings)
        {
        }

        public bool Convert(string inputFile, string outputFile, ConvertSettings settings)
        {
            BeforeConvert(inputFile, outputFile, settings);

            ProcessStartInfo psi = new();

            psi.FileName = settings.EnginePath;

            ItemFactory factory = new ItemFactory();

            ResamplerItem item = factory.Create(inputFile, outputFile, settings);

            psi.Arguments = Builder.Build(item);

            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;

            Process? process = Process.Start(psi);

            if (process == null)
                return false;

            process.WaitForExit();

            AfterConvert(inputFile, outputFile, settings);

            return File.Exists(outputFile);
        }
    }
}