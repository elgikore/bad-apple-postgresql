// See https://aka.ms/new-console-template for more information

using BadApplePostgreSql.Tools;

// Folder path that contains "bad_apple.mp4". Adjust if necessary
string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

// Relative project path
string projectPath = Directory.GetParent(Directory.GetCurrentDirectory())! // from .../bin/debug/...
    .Parent!
    .Parent!
    .FullName;

var totalTime = new TimeDiff();
totalTime.Start();

var ffmpegBadApple = new FfmpegBadApple(folderPath);
ffmpegBadApple.ConvertToJson();

using var npgsqlBadApple = new NpgsqlBadApple(projectPath, ffmpegBadApple.JsonlPath);

// Force collect StringBuilder and temp JSON string
GC.Collect(); 
GC.WaitForPendingFinalizers();
GC.Collect();

npgsqlBadApple.SetupAndAddData();

Console.WriteLine($"Finished task in {totalTime.FormattedElapsedTime()}. Please run the Python script to animate.");
totalTime.Stop();