using Npgsql;

namespace BadApplePostgreSql.Tools;

public class NpgsqlBadApple : IDisposable
{
    // This should be the exact details or else the whole script fails
    private const string ConnString = "Host=localhost;Port=5432;Database=myDatabaseName;Username=myuser;Password=mypassword";
    private NpgsqlConnection _conn;
    private string _loadNeededSqlScript;

    public NpgsqlBadApple(string projectPath)
    {
        if (!Directory.Exists(projectPath)) throw new DirectoryNotFoundException(projectPath);
        
        _conn = new NpgsqlConnection(ConnString);
        _conn.Open();
        _loadNeededSqlScript = Path.Combine(projectPath, "load_needed_things.sql");
    }

    public void SetupAndAddData()
    {
        using var setupData = new NpgsqlCommand(File.ReadAllText(_loadNeededSqlScript), _conn);
        using var addData = new NpgsqlCommand(
            "INSERT INTO Bad_Apple_Frame_Table(Frame_Data) VALUES (@json)", _conn);

    }

    public void Dispose()
    {
        _conn.Dispose();
        GC.SuppressFinalize(this);
    }
}