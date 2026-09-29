using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace UTAUVoiceConverter.Services
{
    public class FileService
    {
        // WAVファイルを取得
        public string[] GetWavFiles(string folder)
        {
            if (!Directory.Exists(folder))
            {
                return new string[0];
            }

            return Directory.GetFiles(folder, "*.wav");
        }

        // 出力フォルダを作成
        public void CreateOutputFolder(string folder)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }
        }

        // 出力ファイル名を作成
        public string GetOutputFilePath(string outputFolder, string inputFile)
        {
            return Path.Combine(outputFolder, Path.GetFileName(inputFile));
        }
    }
}