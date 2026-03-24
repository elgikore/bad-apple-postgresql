using System.Diagnostics;
using System.Text;
using CommunityToolkit.HighPerformance;

namespace BadApplePostgreSql.Tools;

public class FfmpegBadApple
{
    #region Size
    private const int Width = 24;
    private const int Height = 88;
    #endregion

    private readonly string _folderPath;
    private readonly string _fileLocation;
    public string JsonlPath { get; private set; }

    public FfmpegBadApple(string folderPath)
    {
        if (!Directory.Exists(folderPath)) throw new DirectoryNotFoundException(folderPath);
        
        _folderPath = folderPath;
        _fileLocation = Path.Combine(_folderPath, "bad_apple.mp4");
        JsonlPath = "";
    }

    public void ConvertToJson()
    {
        #region PostProcessing
        const string fps = "fps=14"; // So that it ends with a VS Code crash lol
        const string toGrayscale = "format=gray"; // to remove color artifacts after downsizing
        const string cleanupArtifacts = "lut=y='if(gt(val,128),255,0)'"; // cleanup artifacts since the vid only uses
                                                                         // either black or white
                                                                         
        string nearestNeighbor = $"scale={Width}:{Height}:flags=neighbor";
        #endregion

        #region ColorConstants
        const string whiteColor = "█████████████████";
        const string blackColor = "                 ";
        #endregion

        #region FfmpegArgs
        var ffmpegArgs = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = $"-i \"{_fileLocation}\" -vf \"{fps},{nearestNeighbor},{toGrayscale},{cleanupArtifacts}\" -f rawvideo -pix_fmt gray -",
            RedirectStandardOutput = true,
            RedirectStandardError = true, // Discard stderr
            UseShellExecute = false,
            CreateNoWindow = true
        };
        #endregion

        Console.WriteLine("Converting Bad Apple file...");
        
        using var ffmpeg = new Process();
        ffmpeg.StartInfo = ffmpegArgs;
        ffmpeg.Start();
        var ffmpegStdout = ffmpeg.StandardOutput.BaseStream;
        
        var sbJson = FfmpegStreamToJson(ffmpegStdout, blackColor, whiteColor);
        ffmpeg.Close();
        
        JsonlPath = Path.Combine(_folderPath, "bad_apple.jsonl");
        File.WriteAllText(JsonlPath, sbJson.ToString());
        Console.WriteLine($"Saved JSONL to {JsonlPath}.");
    }

    private StringBuilder FfmpegStreamToJson(Stream ffmpegStdout, string blackColor, string whiteColor)
    {
        var sbJson = new StringBuilder();
        var sbFrameData = new StringBuilder();
        var stopwatchTimeDiff = new TimeDiff();
        
        const int frameSize = Width * Height;
        byte[] framebuffer = new byte[frameSize]; // Grayscale
        int frameIdx = 0;
        
        stopwatchTimeDiff.Start();
        while (true)
        {
            #region ReadBuffer
            // Since it isn't guaranteed to have a full frame size when reading, need to account for it
            int bytesRead = 0;

            while (bytesRead < frameSize)
            {
                // frameSize - bytesRead only copies what's left in case nBytes is less than frameSize
                int nBytes = ffmpegStdout.Read(framebuffer, bytesRead, frameSize - bytesRead);
        
                if (nBytes == 0) break; // End of frame
        
                bytesRead += nBytes;
            }
    
            if (bytesRead < frameSize) break; // End of file
            #endregion

            #region WriteJson
            var framebuffer2d = new Span2D<byte>(framebuffer, Height, Width); // Same as numpy.reshape but only 2D
            sbJson.Append("{ ");
            sbJson.Append($"\"frame{frameIdx}\" : [");
            
            for (int rowI = 0; rowI < Height; rowI++)
            {
                sbFrameData.Append("{ ");

                for (int colI = 0; colI < Width; colI++)
                {
                    string color = framebuffer2d[rowI, colI] == 255 ? whiteColor : blackColor;
                    sbFrameData.Append($"\"col{colI}\" : \"{color}\", ");
                }
        
                RemoveLastComma(sbFrameData);
                sbFrameData.Append(" }, ");
            }

            sbJson.Append(sbFrameData);
            RemoveLastComma(sbJson);
            sbJson.Append("]}\n");
            
            sbFrameData.Clear(); // Reset frame entry

            var diffLastFrameRenderTime = stopwatchTimeDiff.GetLastFrameRenderMsAndUpdate();
            Console.Write($"\rRendered frame {frameIdx + 1}. (Elapsed: {stopwatchTimeDiff.FormattedElapsedTime()}");
            Console.Write($@", Frame Render Time: {diffLastFrameRenderTime} ms) ");
            
            frameIdx++;
            #endregion
        }

        Console.WriteLine(); // To create a new line
        
        stopwatchTimeDiff.Stop();
        
        return sbJson;
    }

    private static void RemoveLastComma(StringBuilder sb) { sb.Remove(sb.Length - 2, 2); }
}