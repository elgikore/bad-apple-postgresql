// See https://aka.ms/new-console-template for more information

using BadApplePostgreSql.Tools;
using Npgsql;

// Folder path that contains "bad_apple.mp4". Adjust if necessary
string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

// Relative project path
string projectPath = Directory.GetParent(Directory.GetCurrentDirectory())! // from .../bin/debug/...
    .Parent!
    .Parent!
    .FullName;


var ffmpegBadApple = new FfmpegBadApple(folderPath);
ffmpegBadApple.ConvertToJson();

using var npgsqlBadApple = new NpgsqlBadApple(projectPath, ffmpegBadApple.JsonlPath);
npgsqlBadApple.SetupAndAddData();