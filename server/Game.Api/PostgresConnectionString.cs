using Npgsql;

namespace Game.Api;

public static class PostgresConnectionString
{
    // Render daje adresu u obliku postgresql://user:pass@host:port/db,
    // a Npgsql ocekuje Host=...;Username=...
    public static string From(string value)
    {
        if (!value.StartsWith("postgres://") && !value.StartsWith("postgresql://"))
            return value;

        var uri = new Uri(value);
        var userInfo = uri.UserInfo.Split(':', 2);

        return new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = Uri.UnescapeDataString(userInfo[1]),
            SslMode = SslMode.Prefer
        }.ConnectionString;
    }
}
