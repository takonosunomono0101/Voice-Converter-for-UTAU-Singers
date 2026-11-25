using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UTAUVoiceConverter.Models
{
    public class ConvertSettings
    {
        public string InputFolder { get; set; } = "";

        public string OutputFolder { get; set; } = "";

        public string EnginePath { get; set; } = "";

        public string Flags { get; set; } = "";

        public int Pitch { get; set; } = 100;

        public int Velocity { get; set; } = 100;

        public EngineType Engine { get; set; } = EngineType.Resampler;

        public int Tempo { get; set; } = 120;

        public Dictionary<EngineType, string> EnginePaths { get; set; } = new Dictionary<EngineType, string>();
    }
}