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

// This should be the exact details or else the whole script fails
string connString = "Host=localhost;Port=5432;Database=myDatabaseName;Username=myuser;Password=mypassword";

using var conn = new NpgsqlConnection(connString);
conn.Open();



using var setupData = new NpgsqlCommand(File.ReadAllText($"{projectPath}/load_needed_things.sql"), conn);
using var addData = new NpgsqlCommand(
    "INSERT INTO Bad_Apple_Frame_Table(Frame_Data) VALUES (@json)", conn);

setupData.ExecuteNonQuery();

foreach (var line in File.ReadLines($"{folderPath}/bad_apple.jsonl"))
{
    addData.Parameters.Clear();
    addData.Parameters.AddWithValue("json", NpgsqlTypes.NpgsqlDbType.Jsonb, line);
    addData.ExecuteNonQuery();
}