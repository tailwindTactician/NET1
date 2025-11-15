using Npgsql;
using System.Data;

namespace Infrastructure.Database;

public class DbContext
{
    private readonly string _connectionString;
    string connstring = "Host=localhost;Port=5432;Database=Task;Username=postgres;Password=1234;";

    public DbContext(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IDbConnection CreateConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}