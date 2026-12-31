using Npgsql;
using DotNetEnv;

public static class DbConnection
{
    private static readonly string connectionString = Environment.GetEnvironmentVariable("DATABASE_URL") ?? throw new InvalidOperationException("DATABASE_URL environment variable is not set.");

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connectionString);
    }
}