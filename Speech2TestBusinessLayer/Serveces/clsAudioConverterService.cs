using Speech2TestBusinessLayer.Serveces;

public static class clsAudioConverterServices
{
    /// <summary>
    /// Converts any supported media file (audio or video) into a WAV file
    /// formatted for speech recognition processing.
    /// </summary>
    /// <remarks>
    /// This method uses FFmpeg to extract the audio stream from the input media file
    /// and converts it to a mono WAV file with a sample rate of 16 kHz.
    /// The generated WAV file is stored in the application's <c>wavFiles</c> directory
    /// with a unique file name.
    /// </remarks>
    /// <param name="inputMedia">
    /// The full path to the input media file. This can be an audio file (e.g., MP3, WAV, AAC)
    /// or a video file (e.g., MP4, MKV, AVI) containing an audio stream.
    /// </param>
    /// <returns>
    /// The full file path of the generated WAV file.
    /// </returns>
    /// <exception cref="FileNotFoundException">
    /// Thrown when the specified input media file does not exist.
    /// </exception>
    /// <exception cref="Exception">
    /// Thrown if the FFmpeg conversion process fails.
    /// </exception>
    public static string ConvertToWav(string inputMedia)
    {
        if (!File.Exists(inputMedia))
        {
            throw new FileNotFoundException("Input media file not found.", inputMedia);
        }

        string folderPath = clsFileHelperServices.EnsureWavFolderExists();
        string outputPath = clsFileHelperServices.GenerateUniqueWavPath(folderPath);

        clsFileHelperServices.RunFFmpegConversion(inputMedia, outputPath);

        return outputPath;
    }

}