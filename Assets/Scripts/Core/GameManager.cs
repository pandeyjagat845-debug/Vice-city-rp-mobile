using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Main Game Manager - Handles core game initialization and state
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private PlayerManager playerManager;
    [SerializeField] private MapManager mapManager;
    [SerializeField] private NetworkManager networkManager;
    [SerializeField] private EconomyManager economyManager;
    [SerializeField] private UIManager uiManager;

    private GameState currentGameState;

    public enum GameState
    {
        Loading,
        MainMenu,
        CharacterCreation,
        InGame,
        Paused,
        Disconnected
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        Debug.Log("[GameManager] Initializing Vice City RP Mobile");

        // Initialize managers in order
        networkManager.Initialize();
        mapManager.Initialize();
        playerManager.Initialize();
        economyManager.Initialize();
        uiManager.Initialize();

        SetGameState(GameState.MainMenu);
    }

    public void SetGameState(GameState newState)
    {
        if (currentGameState == newState) return;

        Debug.Log($"[GameManager] Changing state from {currentGameState} to {newState}");
        currentGameState = newState;

        switch (newState)
        {
            case GameState.CharacterCreation:
                uiManager.ShowCharacterCreationScreen();
                break;
            case GameState.InGame:
                uiManager.ShowGameHUD();
                playerManager.SpawnPlayer();
                break;
            case GameState.Paused:
                Time.timeScale = 0f;
                uiManager.ShowPauseMenu();
                break;
        }
    }

    public GameState GetGameState() => currentGameState;

    private void OnApplicationQuit()
    {
        playerManager.SavePlayerData();
        Debug.Log("[GameManager] Game closed - Player data saved");
    }
}
