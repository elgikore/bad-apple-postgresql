using Npgsql;

namespace BadApplePostgreSql.Tools;

public class NpgsqlBadApple : IDisposable
{
    // This should be the exact details or else the whole script fails
    private const string ConnString = "Host=localhost;Port=5432;Database=myDatabaseName;Username=myuser;Password=mypassword";
    
    private readonly NpgsqlConnection _conn;
    private readonly string _loadNeededSqlScript;
    private readonly string _jsonlPath;

    public NpgsqlBadApple(string projectPath, string jsonlPath)
    {
        if (!Directory.Exists(projectPath)) throw new DirectoryNotFoundException(projectPath);
        if (!File.Exists(jsonlPath)) throw new FileNotFoundException(jsonlPath);
        
        _conn = new NpgsqlConnection(ConnString);
        _conn.Open();
        _loadNeededSqlScript = Path.Combine(projectPath, "load_needed_things.sql");
        _jsonlPath = jsonlPath;
    }

    public void SetupAndAddData()
    {
        Console.WriteLine("Setting up and adding data to PostgreSQL...");
        
        using var setupData = new NpgsqlCommand(File.ReadAllText(_loadNeededSqlScript), _conn);
        using var addData = new NpgsqlCommand(
            "INSERT INTO Bad_Apple_Frame_Table(Frame_Data) VALUES (@json)", _conn);
        var stopwatchTimeDiff = new TimeDiff();
        int lineIdx = 0;
        
        setupData.ExecuteNonQuery();

        stopwatchTimeDiff.Start();
        foreach (var line in File.ReadLines(_jsonlPath))
        {
            addData.Parameters.Clear();
            addData.Parameters.AddWithValue("json", NpgsqlTypes.NpgsqlDbType.Jsonb, line);
            addData.ExecuteNonQuery();
            
            var diffLastFrameRenderTime = stopwatchTimeDiff.GetLastFrameRenderMsAndUpdate();
            Console.Write($"Added line {lineIdx + 1}. (Elapsed: {stopwatchTimeDiff.FormattedElapsedTime()}");
            Console.WriteLine($@", INSERT Time: {diffLastFrameRenderTime} ms)");
            
            lineIdx++;
        }
        
        stopwatchTimeDiff.Stop();
        Console.WriteLine("Finished adding data to PostgreSQL.");
    }

    public void Dispose()
    {
        _conn.Dispose();
        GC.SuppressFinalize(this);
    }
}