using Game.Persistence;
using Npgsql;

namespace Game.Tests.Persistence;

public class PostgresConnectionStringTests
{
    private static NpgsqlConnectionStringBuilder Parse(string databaseUrl) =>
        new(PostgresConnectionString.From(databaseUrl));

    [Fact]
    public void Npgsql_oblik_prolazi_neizmenjen()
    {
        var b = Parse("Host=postgres;Port=5432;Database=kavga;Username=kavga;Password=tajna");

        Assert.Equal("postgres", b.Host);
        Assert.Equal("kavga", b.Database);
        Assert.Equal("tajna", b.Password);
    }

    [Theory]
    [InlineData("postgresql://kavga:tajna@db.example.com:6543/kavga")]
    [InlineData("postgres://kavga:tajna@db.example.com:6543/kavga")]
    public void Url_oblik_se_prevodi(string url)
    {
        var b = Parse(url);

        Assert.Equal("db.example.com", b.Host);
        Assert.Equal(6543, b.Port);
        Assert.Equal("kavga", b.Database);
        Assert.Equal("kavga", b.Username);
        Assert.Equal("tajna", b.Password);
    }

    [Fact]
    public void Url_bez_porta_koristi_5432() =>
        Assert.Equal(5432, Parse("postgresql://kavga:tajna@localhost/kavga").Port);

    [Fact]
    public void Url_bez_lozinke() =>
        Assert.Null(Parse("postgresql://kavga@localhost/kavga").Password);

    [Fact]
    public void Url_sa_enkodovanim_znakovima_u_lozinci() =>
        Assert.Equal("ta:j@na", Parse("postgresql://kavga:ta%3Aj%40na@localhost/kavga").Password);

    [Fact]
    public void Url_query_parametri_se_prenose()
    {
        var b = Parse("postgresql://kavga:tajna@localhost/kavga?sslmode=require&channel_binding=require");

        Assert.Equal(SslMode.Require, b.SslMode);
        Assert.Equal(ChannelBinding.Require, b.ChannelBinding);
    }

    [Fact]
    public void Gss_enkripcija_je_podrazumevano_iskljucena()
    {
        Assert.Equal(GssEncryptionMode.Disable, Parse("Host=localhost;Username=kavga").GssEncryptionMode);
        Assert.Equal(GssEncryptionMode.Disable, Parse("postgresql://kavga@localhost/kavga").GssEncryptionMode);
    }

    [Fact]
    public void Prazan_string_nije_dozvoljen() =>
        Assert.Throws<ArgumentException>(() => PostgresConnectionString.From(" "));
}
