using System.Diagnostics;

namespace Speech2TestBusinessLayer.Serveces
{
    public class clsFileHelperServices
    {
        public static void DeleteFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("File not found.", filePath);
            }

            File.Delete(filePath);
        }

        public static string EnsureWavFolderExists()
        {
            string folderPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "TempExports");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            return folderPath;
        }

        public static string GenerateUniqueWavPath(string folderPath)
        {
            string fileName = Guid.NewGuid().ToString() + ".wav";
            string path = Path.Combine(folderPath, fileName);

            return path;
        }

        public static void RunFFmpegConversion(string input, string output)
        {
            using (var process = new Process())
            {
                process.StartInfo.FileName = "ffmpeg";
                process.StartInfo.Arguments = $"-i \"{input}\" -ac 1 -ar 16000 \"{output}\""; ;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.CreateNoWindow = true;

                process.Start();
                process.WaitForExit();
            }
        }
    }
}
