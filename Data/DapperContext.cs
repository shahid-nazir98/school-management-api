using System.Data;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
namespace SchoolApp.API.Data
{
public class DapperContext
{
    private readonly IConfiguration _config;
    private readonly string _connectionString;

    public DapperContext(IConfiguration config)
    {
        _config = config;
        _connectionString = _config.GetConnectionString("DefaultConnection");
    }

    public IDbConnection CreateConnection()
        => new SqliteConnection(_connectionString);
}
}