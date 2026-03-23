namespace BadApplePostgreSql.Conversion;

public class FfmpegBadApple
{
    #region Size
    private const int width = 26;
    private const int height = 100;
    #endregion

    private string _folderPath;
    private string _fileLocation;

    public FfmpegBadApple(string folderPath)
    {
        if (!Directory.Exists(folderPath)) throw new DirectoryNotFoundException(folderPath);
        
        _folderPath = folderPath;
        _fileLocation = Path.Combine(_folderPath, "bad_apple.mp4");
    }

    public void ConvertToJson()
    {
        #region PostProcessing
        const string fps = "fps=30";
        const string toGrayscale = "format=gray"; // to remove color artifacts after downsizing
        const string cleanupArtifacts = "lut=y='if(gt(val,128),255,0)'"; // cleanup artifacts since the vid only uses either
                                                                         // black or white
        string nearestNeighbor = $"scale={width}:{height}:flags=neighbor";
        #endregion
        
        
        
    }
}