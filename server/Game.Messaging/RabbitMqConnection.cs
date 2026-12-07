using RabbitMQ.Client;

namespace Game.Messaging;

// Jedna deljena konekcija za celu aplikaciju.
public sealed class RabbitMqConnection(string url) : IAsyncDisposable
{
    private readonly SemaphoreSlim _lock = new(1, 1);
    private IConnection? _connection;

    public async Task<IConnection> GetAsync(CancellationToken ct = default)
    {
        await _lock.WaitAsync(ct);
        try
        {
            if (_connection is null)
            {
                var factory = new ConnectionFactory
                {
                    Uri = new Uri(url),
                    ClientProvidedName = "kavga-api",
                    RequestedConnectionTimeout = TimeSpan.FromSeconds(5),
                    // Posle pada brokera konekcija se sama obnavlja.
                    AutomaticRecoveryEnabled = true,
                };
                _connection = await factory.CreateConnectionAsync(ct);
            }
            return _connection;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<bool> CanConnectAsync(CancellationToken ct = default)
    {
        try
        {
            return (await GetAsync(ct)).IsOpen;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_connection is not null)
            await _connection.DisposeAsync();
    }
}
