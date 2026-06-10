using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages player character, stats, and progression
/// </summary>
public class PlayerManager : MonoBehaviour
{
    public static PlayerManager Instance { get; private set; }

    [SerializeField] private Transform spawnPoint;
    private PlayerCharacter playerCharacter;
    private PlayerData playerData;
    private InventoryManager inventoryManager;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[PlayerManager] Initializing");
        inventoryManager = GetComponent<InventoryManager>();
        LoadPlayerData();
    }

    public void CreateNewCharacter(CharacterCreationData creationData)
    {
        playerData = new PlayerData
        {
            playerId = System.Guid.NewGuid().ToString(),
            characterName = creationData.name,
            age = creationData.age,
            gender = creationData.gender,
            skinTone = creationData.skinTone,
            money = 5000,
            experience = 0,
            level = 1,
            health = 100,
            armor = 0,
            hunger = 100,
            thirst = 100,
            createdAt = System.DateTime.Now.ToString()
        };

        SavePlayerData();
        Debug.Log($"[PlayerManager] Character '{creationData.name}' created");
    }

    public void SpawnPlayer()
    {
        if (playerCharacter == null)
        {
            GameObject playerObj = Instantiate(Resources.Load<GameObject>("Prefabs/Player"), spawnPoint.position, Quaternion.identity);
            playerCharacter = playerObj.GetComponent<PlayerCharacter>();
            playerCharacter.Initialize(playerData);
        }
        Debug.Log($"[PlayerManager] Player spawned at {spawnPoint.position}");
    }

    public void AddMoney(int amount)
    {
        playerData.money += amount;
        Debug.Log($"[PlayerManager] Money updated: +{amount} | Total: {playerData.money}");
    }

    public void RemoveMoney(int amount)
    {
        if (playerData.money >= amount)
        {
            playerData.money -= amount;
            Debug.Log($"[PlayerManager] Money removed: -{amount} | Total: {playerData.money}");
        }
        else
        {
            Debug.LogWarning("[PlayerManager] Insufficient funds");
        }
    }

    public void AddExperience(int amount)
    {
        playerData.experience += amount;
        CheckLevelUp();
    }

    private void CheckLevelUp()
    {
        int requiredXP = playerData.level * 1000;
        if (playerData.experience >= requiredXP)
        {
            playerData.level++;
            playerData.experience -= requiredXP;
            Debug.Log($"[PlayerManager] Level Up! New Level: {playerData.level}");
        }
    }

    public void TakeDamage(int damage)
    {
        playerData.health -= damage;
        if (playerData.health <= 0)
        {
            PlayerDeath();
        }
    }

    public void Heal(int amount)
    {
        playerData.health = Mathf.Min(playerData.health + amount, 100);
    }

    private void PlayerDeath()
    {
        Debug.Log("[PlayerManager] Player died");
        // Implement death mechanics
        SpawnPlayer();
        RemoveMoney(playerData.money / 10); // Lose 10% of money
    }

    public void SavePlayerData()
    {
        string json = JsonUtility.ToJson(playerData);
        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();
        Debug.Log("[PlayerManager] Player data saved");
    }

    public void LoadPlayerData()
    {
        if (PlayerPrefs.HasKey("PlayerData"))
        {
            string json = PlayerPrefs.GetString("PlayerData");
            playerData = JsonUtility.FromJson<PlayerData>(json);
            Debug.Log("[PlayerManager] Player data loaded");
        }
    }

    public PlayerData GetPlayerData() => playerData;
    public PlayerCharacter GetPlayerCharacter() => playerCharacter;
}

[System.Serializable]
public class PlayerData
{
    public string playerId;
    public string characterName;
    public int age;
    public string gender;
    public string skinTone;
    public int money;
    public int experience;
    public int level;
    public int health;
    public int armor;
    public int hunger;
    public int thirst;
    public string createdAt;
}

[System.Serializable]
public class CharacterCreationData
{
    public string name;
    public int age;
    public string gender;
    public string skinTone;
}
