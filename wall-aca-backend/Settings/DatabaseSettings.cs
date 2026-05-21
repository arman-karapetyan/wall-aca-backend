namespace wall_aca_backend.Settings;

public class DatabaseSettings
{
    public string Provider { get; set; } = "Sqlite";
    public SqliteDatabaseSettings Sqlite { get; set; } = new();
    public PostgreSqlDatabaseSettings PostgreSQL { get; set; } = new();
}

public class SqliteDatabaseSettings
{
    public string ConnectionString { get; set; } = "Data Source=wall-aca.db";
}

public class PostgreSqlDatabaseSettings
{
    public string ConnectionString { get; set; } = string.Empty;
}

public static class DatabaseProviders
{
    public const string Sqlite = "Sqlite";
    public const string PostgreSQL = "PostgreSQL";
}
