using System;
using Microsoft.AspNetCore.SignalR.Client;
using UnityEngine;

// Zakaci na prazan GameObject i pritisni Play.
public class ServerConnectionTest : MonoBehaviour
{
    [SerializeField] private string serverUrl = "http://localhost:8080";

    private HubConnection connection;

    private async void Start()
    {
        connection = new HubConnectionBuilder()
            .WithUrl(serverUrl.TrimEnd('/') + "/hubs/game")
            .WithAutomaticReconnect()
            .Build();

        try
        {
            await connection.StartAsync();
            var reply = await connection.InvokeAsync<string>("Ping", "Unity");
            Debug.Log(reply);
        }
        catch (Exception e)
        {
            Debug.LogError("Veza sa serverom nije uspela: " + e.Message);
        }
    }

    private async void OnDestroy()
    {
        if (connection != null)
            await connection.DisposeAsync();
    }
}
