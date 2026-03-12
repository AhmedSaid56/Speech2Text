using System.Text;
using Vosk;
using System.Text.Json;

namespace Speech2TestBusinessLayer.Serveces
{
    public class clsSpeechRecognitionService
    {

        private static string ExtractText(string json)
        {
            using (JsonDocument doc = JsonDocument.Parse(json))
            {
                if (doc.RootElement.TryGetProperty("text", out JsonElement text))
                {
                    return text.GetString() ?? "";
                }
            }

            return "";
        }

        public static async Task<string> ConvertWAVtoTextAsync(string modelPath, string wavFile)
        {
            return await Task.Run(() =>
            {
                if (!File.Exists(wavFile))
                {
                    throw new Exception($"File not found: {wavFile}");
                }

                StringBuilder resultText = new StringBuilder();

                using (var model = new Model(modelPath))
                using (var rec = new VoskRecognizer(model, 16000.0f))
                using (var fs = File.OpenRead(wavFile))
                {
                    byte[] buffer = new byte[32768];
                    int bytesRead;

                    fs.Seek(44, SeekOrigin.Begin);

                    while ((bytesRead = fs.Read(buffer, 0, buffer.Length)) > 0)
                    {
                        if (rec.AcceptWaveform(buffer, bytesRead))
                        {
                            string result = rec.Result();
                            string text = ExtractText(result);

                            if (!string.IsNullOrWhiteSpace(text))
                                resultText.Append(text + " ");
                        }
                    }

                    string finalResult = ExtractText(rec.FinalResult());

                    if (!string.IsNullOrWhiteSpace(finalResult))
                        resultText.Append(finalResult);
                }

                return resultText.ToString().Trim();
            });
        }
    }
}
