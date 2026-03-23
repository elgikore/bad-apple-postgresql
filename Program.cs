// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using System.Text;
using CommunityToolkit.HighPerformance;

// Name of the vid should be "bad_apple.mp4". Adjust the folder path if necessary
string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
string fileLocation = $"{folderPath}/bad_apple.mp4";


// ffmpeg filters
const int width = 240;
const int height = 180;
const string fps = "fps=30";
string nearestNeighbor = $"scale={width}:{height}:flags=neighbor";
const string toGrayscale = "format=gray"; // to remove color artifacts after downsizing
const string cleanupArtifacts = "lut=y='if(gt(val,128),255,0)'"; // cleanup artifacts since the vid only uses either
                                                                 // black or white

var ffmpegArgs = new ProcessStartInfo
{
    FileName = "ffmpeg",
    Arguments = $"-ss 5 -i \"{fileLocation}\" -vf \"{fps},{nearestNeighbor},{toGrayscale},{cleanupArtifacts}\" -f rawvideo -pix_fmt gray -frames:v 2 -",
    RedirectStandardOutput = true,
    UseShellExecute = false,
    CreateNoWindow = true
};
        
using var ffmpeg = new Process();
ffmpeg.StartInfo = ffmpegArgs;
ffmpeg.Start();

// Pipe handling
int frameSize = width * height; // Grayscale

var ffmpegStdout = ffmpeg.StandardOutput.BaseStream;
byte[] framebuffer = new byte[frameSize];
int frameIdx = 0;

var sbJson = new StringBuilder();
var sbFrameData = new StringBuilder();

sbJson.Append("{\n");

while (true)
{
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
    
    var framebuffer2d = new Span2D<byte>(framebuffer, height, width); // Same as numpy.reshape

    sbJson.Append($"\"frame{frameIdx}\" : [");
    
    
    for (int rowI = 0; rowI < height; rowI++)
    {
        sbFrameData.Append("{ ");
        
        for (int colI = 0; colI < width; colI++) sbFrameData.Append($"\"col{colI}\" : {framebuffer2d[rowI, colI]}, ");
        
        sbFrameData.Remove(sbFrameData.Length - 2, 2); // remove last comma
        sbFrameData.Append(" }, ");
    }

    sbJson.Append(sbFrameData);
    sbJson.Remove(sbJson.Length - 2, 2); // remove last comma
    sbJson.Append("],\n");
    sbFrameData.Clear(); // Reset frame entry
    
    frameIdx++;
}

sbJson.Remove(sbJson.Length - 2, 2); // remove last comma
sbJson.Append("\n}");

File.WriteAllText($"{folderPath}/bad_apple.json", sbJson.ToString());