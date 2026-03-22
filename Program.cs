// See https://aka.ms/new-console-template for more information

using System.Diagnostics;


// IN/OUT file paths
string fileLocation = $"{Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)}";


// ffmpeg filters
const string width = "240";
const string height = "180";
const string fps = "fps=30";
const string nearestNeighbor = $"scale={width}:{height}:flags=neighbor";
const string toGrayscale = "format=gray"; // to remove color artifacts after downsizing
const string cleanupArtifacts = "lut=y='if(gt(val,128),255,0)'"; // cleanup artifacts since the vid only uses either
                                                                 // black or white

var ffmpegArgs = new ProcessStartInfo
{
    FileName = "ffmpeg",
    Arguments = $"-i \"{fileLocation}\" -vf \"{fps},{nearestNeighbor},{toGrayscale},{cleanupArtifacts}\" -f rawvideo -pix_fmt gray -",
    RedirectStandardOutput = true,
    UseShellExecute = false,
    CreateNoWindow = true
};
        
using var ffmpeg = new Process();
ffmpeg.StartInfo = ffmpegArgs;
ffmpeg.Start();

ffmpeg.WaitForExit();
ffmpeg.Close();