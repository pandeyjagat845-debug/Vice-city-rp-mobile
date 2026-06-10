using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Handles multiplayer networking and player synchronization
/// </summary>
public class NetworkManager : MonoBehaviour
{
    public static NetworkManager Instance { get; private set; }

    private bool isConnected = false;
    private Dictionary<string, RemotePlayer> remotePlayers = new Dictionary<string, RemotePlayer>();
    private string serverAddress = "localhost:3000";

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[NetworkManager] Initializing Network System");
        ConnectToServer();
    }

    public void ConnectToServer()
    {
        Debug.Log($"[NetworkManager] Connecting to server: {serverAddress}");
        
        // Simulate connection for now
        isConnected = true;
        Debug.Log("[NetworkManager] Connected to server successfully");
        
        // In production, use Mirror or Photon PUN 2
        // NetworkManager.Singleton.StartClient();
    }

    public void DisconnectFromServer()
    {
        if (isConnected)
        {
            isConnected = false;
            remotePlayers.Clear();
            Debug.Log("[NetworkManager] Disconnected from server");
        }
    }

    public void SendPlayerPosition(Vector3 position, Quaternion rotation)
    {
        if (!isConnected) return;

        // Send position update to server
        var positionData = new PlayerPositionData
        {
            playerId = PlayerManager.Instance.GetPlayerData().playerId,
            position = position,
            rotation = rotation.eulerAngles,
            timestamp = System.DateTime.Now.ToString()
        };

        // Send via WebSocket/Network
        Debug.Log($"[NetworkManager] Sending position update: {position}");
    }

    public void AddRemotePlayer(string playerId, string playerName, Vector3 position)
    {
        if (!remotePlayers.ContainsKey(playerId))
        {
            remotePlayers.Add(playerId, new RemotePlayer
            {
                playerId = playerId,
                playerName = playerName,
                position = position
            });
            Debug.Log($"[NetworkManager] Remote player added: {playerName}");
        }
    }

    public void RemoveRemotePlayer(string playerId)
    {
        if (remotePlayers.ContainsKey(playerId))
        {
            remotePlayers.Remove(playerId);
            Debug.Log($"[NetworkManager] Remote player removed: {playerId}");
        }
    }

    public void UpdateRemotePlayerPosition(string playerId, Vector3 position)
    {
        if (remotePlayers.ContainsKey(playerId))
        {
            remotePlayers[playerId].position = position;
        }
    }

    public Dictionary<string, RemotePlayer> GetRemotePlayers() => remotePlayers;
    public bool IsConnected() => isConnected;
}

[System.Serializable]
public class RemotePlayer
{
    public string playerId;
    public string playerName;
    public Vector3 position;
    public Quaternion rotation;
}

[System.Serializable]
public class PlayerPositionData
{
    public string playerId;
    public Vector3 position;
    public Vector3 rotation;
    public string timestamp;
}
