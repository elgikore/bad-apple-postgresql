// See https://aka.ms/new-console-template for more information

using System.Diagnostics;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;


// Name of the vid should be "bad_apple.mp4". Adjust the folder path if necessary
string fileLocation = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/bad_apple.mp4";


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
    Arguments = $"-ss 5 -i \"{fileLocation}\" -vf \"{fps},{nearestNeighbor},{toGrayscale},{cleanupArtifacts}\" -f rawvideo -pix_fmt gray -frames:v 1 -",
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
// int frameIdx = 0;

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

    using var image = Image.LoadPixelData<L8>(framebuffer, width, height);
    image.Save($"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}/debug_frame.jpg");


    // frameIdx++;
}