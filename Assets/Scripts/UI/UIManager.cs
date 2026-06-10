using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages all UI screens and HUD elements
/// </summary>
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private Canvas mainCanvas;
    private GameObject mainMenuScreen;
    private GameObject gameHUD;
    private GameObject characterCreationScreen;
    private GameObject pauseMenuScreen;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[UIManager] Initializing UI System");
        LoadUIScreens();
    }

    private void LoadUIScreens()
    {
        // Load prefabs
        mainMenuScreen = Resources.Load<GameObject>("UI/MainMenuScreen");
        gameHUD = Resources.Load<GameObject>("UI/GameHUD");
        characterCreationScreen = Resources.Load<GameObject>("UI/CharacterCreationScreen");
        pauseMenuScreen = Resources.Load<GameObject>("UI/PauseMenuScreen");
    }

    public void ShowMainMenu()
    {
        ClearCanvas();
        if (mainMenuScreen != null)
        {
            Instantiate(mainMenuScreen, mainCanvas.transform);
        }
        Debug.Log("[UIManager] Main menu displayed");
    }

    public void ShowCharacterCreationScreen()
    {
        ClearCanvas();
        if (characterCreationScreen != null)
        {
            Instantiate(characterCreationScreen, mainCanvas.transform);
        }
        Debug.Log("[UIManager] Character creation screen displayed");
    }

    public void ShowGameHUD()
    {
        ClearCanvas();
        if (gameHUD != null)
        {
            Instantiate(gameHUD, mainCanvas.transform);
        }
        Debug.Log("[UIManager] Game HUD displayed");
    }

    public void ShowPauseMenu()
    {
        if (pauseMenuScreen != null)
        {
            Instantiate(pauseMenuScreen, mainCanvas.transform);
        }
        Debug.Log("[UIManager] Pause menu displayed");
    }

    public void ShowNotification(string message, float duration = 3f)
    {
        // Create notification UI element
        GameObject notificationGO = new GameObject("Notification");
        RectTransform rt = notificationGO.AddComponent<RectTransform>();
        rt.SetParent(mainCanvas.transform);
        rt.anchoredPosition = new Vector2(0, 100);
        rt.sizeDelta = new Vector2(400, 50);

        Image bg = notificationGO.AddComponent<Image>();
        bg.color = new Color(0, 0, 0, 0.8f);

        Text text = notificationGO.AddComponent<Text>();
        text.text = message;
        text.font = Resources.Load<Font>("Fonts/Arial");
        text.fontSize = 20;
        text.alignment = TextAnchor.MiddleCenter;
        text.color = Color.white;

        Destroy(notificationGO, duration);
    }

    public void UpdatePlayerStats(int health, int armor, int money, int level)
    {
        // Find and update HUD elements
        Text healthText = mainCanvas.GetComponentInChildren<Text>();
        if (healthText != null)
        {
            healthText.text = $"Health: {health} | Armor: {armor} | Money: ${money} | Level: {level}";
        }
    }

    private void ClearCanvas()
    {
        foreach (Transform child in mainCanvas.transform)
        {
            Destroy(child.gameObject);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameState currentState = GameManager.Instance.GetGameState();
            if (currentState == GameManager.GameState.InGame)
            {
                GameManager.Instance.SetGameState(GameManager.GameState.Paused);
            }
        }
    }
}
