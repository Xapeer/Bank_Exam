using System.Data;
using Npgsql;

namespace WebApi.Data;

public interface IDbContext
{
    public IDbConnection GetConnection();
}

public class DbContext : IDbContext
{
    private string _connectionString;

    public DbContext(IConfiguration config)
    {
        _connectionString = config.GetConnectionString(_connectionString);
    }


    public IDbConnection GetConnection()
    {
        return new NpgsqlConnection(_connectionString);
    }
}