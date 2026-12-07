using System;
using System.Threading.Tasks;
using Game.Contracts;
using Microsoft.AspNetCore.SignalR.Client;
using UnityEngine;

/// <summary>
/// Proba veze sa serverom: povezuje se na SignalR hub i zove Ping.
/// Zakaci na prazan GameObject i pritisni Play. U konzoli treba da pise "pong: Unity".
/// Potrebno: SignalR klijent (NuGetForUnity) i Game.Contracts.dll u Assets/Plugins/Shared (dotnet build).
/// </summary>
public class ServerConnectionTest : MonoBehaviour
{
    [SerializeField] private string serverUrl = "http://localhost:8080";
    [SerializeField] private string pingMessage = "Unity";

    private HubConnection connection;

    private async void Start()
    {
        var hubUrl = serverUrl.TrimEnd('/') + HubRoutes.Game;

        connection = new HubConnectionBuilder()
            .WithUrl(hubUrl)
            .WithAutomaticReconnect()
            .Build();

        connection.Reconnecting += error =>
        {
            Debug.LogWarning("Veza sa serverom je prekinuta, ponovo se povezujem... " + error?.Message);
            return Task.CompletedTask;
        };
        connection.Reconnected += _ =>
        {
            Debug.Log("Ponovo povezan sa serverom.");
            return Task.CompletedTask;
        };
        connection.Closed += error =>
        {
            if (error != null)
                Debug.LogWarning("Veza sa serverom je zatvorena: " + error.Message);
            return Task.CompletedTask;
        };

        try
        {
            Debug.Log("Povezujem se na " + hubUrl);
            await connection.StartAsync();
            await Ping();
        }
        catch (Exception e)
        {
            Debug.LogError("Veza sa serverom nije uspela: " + e.Message);
        }
    }

    [ContextMenu("Ping")]
    private async void PingFromInspector()
    {
        try
        {
            await Ping();
        }
        catch (Exception e)
        {
            Debug.LogError("Ping nije uspeo: " + e.Message);
        }
    }

    private async Task Ping()
    {
        if (connection == null || connection.State != HubConnectionState.Connected)
        {
            Debug.LogWarning("Nije povezan sa serverom.");
            return;
        }

        var reply = await connection.InvokeAsync<string>("Ping", pingMessage);
        Debug.Log(reply);
    }

    private async void OnDestroy()
    {
        if (connection == null)
            return;

        try
        {
            await connection.DisposeAsync();
        }
        catch (Exception e)
        {
            Debug.LogWarning("Greska pri zatvaranju veze: " + e.Message);
        }
    }
}
