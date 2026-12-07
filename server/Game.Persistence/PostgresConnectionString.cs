using Npgsql;

namespace Game.Persistence;

public static class PostgresConnectionString
{
    // DATABASE_URL moze biti Npgsql oblik (Host=...;Username=...)
    // ili URL oblik postgresql://user:pass@host:port/db?sslmode=require.
    public static string From(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("DATABASE_URL je prazan.", nameof(value));

        var builder = IsUrl(value) ? FromUrl(value) : new NpgsqlConnectionStringBuilder(value);

        // Bez Kerberos-a: aspnet slika nema libgssapi, a Npgsql bi inace pokusao GSS enkripciju
        // (i ispisao gresku u log). Moze se ukljuciti eksplicitno u DATABASE_URL.
        if (!ContainsKey(value, "gssencmode") && !ContainsKey(value, "gss encryption mode"))
            builder.GssEncryptionMode = GssEncryptionMode.Disable;

        return builder.ConnectionString;
    }

    private static bool IsUrl(string value) =>
        value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
        value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase);

    private static bool ContainsKey(string value, string key) =>
        value.Contains(key, StringComparison.OrdinalIgnoreCase);

    private static NpgsqlConnectionStringBuilder FromUrl(string value)
    {
        var uri = new Uri(value);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(userInfo[0]),
        };

        if (userInfo.Length > 1)
            builder.Password = Uri.UnescapeDataString(userInfo[1]);

        // Parametri iz query stringa (npr. sslmode=require) prepisuju se u connection string.
        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = pair.Split('=', 2);
            // libpq imena (channel_binding) -> Npgsql imena (ChannelBinding); velicina slova nije bitna.
            var key = Uri.UnescapeDataString(kv[0]).Replace("_", "");
            builder[key] = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : "";
        }

        return builder;
    }
}
