using MySqlConnector;

var host = Environment.GetEnvironmentVariable("DB_HOST") ?? "127.0.0.1";
var db   = Environment.GetEnvironmentVariable("DB_NAME") ?? "myDB";
var pwd  = Environment.GetEnvironmentVariable("DB_PWD")  ?? "123";
var cs = $"Server={host};Database={db};User ID=root;Password={pwd};SslMode=None;AllowPublicKeyRetrieval=true;";

for (int i = 1; i <= 10; i++)
{
    try
    {
        using var conn = new MySqlConnection(cs);
        conn.Open();
        using var cmd = new MySqlCommand("INSERT INTO emp(id,name,city) VALUES (@id,@n,@c)", conn);
        cmd.Parameters.AddWithValue("@id", Random.Shared.Next(100, 100000));
        cmd.Parameters.AddWithValue("@n", "israa-dotnet");
        cmd.Parameters.AddWithValue("@c", "Mahdia");
        cmd.ExecuteNonQuery();
        Console.WriteLine("new Line inserted");
        break;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"MysqlError (essai {i}) : {ex.Message}");
        Thread.Sleep(3000);
    }
}
