using Microsoft.AspNetCore.SignalR;

namespace Game.Api;

public class GameHub : Hub
{
    // Probna metoda za proveru veze iz Unity-ja.
    public string Ping(string message) => $"pong: {message}";
}
