using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages NPCs, interactions, and AI
/// </summary>
public class NPCManager : MonoBehaviour
{
    public static NPCManager Instance { get; private set; }

    private Dictionary<string, NPC> npcs = new Dictionary<string, NPC>();
    private Dictionary<string, Quest> availableQuests = new Dictionary<string, Quest>();

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[NPCManager] Initializing NPC System");
        SpawnNPCs();
        LoadQuests();
    }

    private void SpawnNPCs()
    {
        // Spawn NPCs at key locations
        SpawnNPC("Tommy", "Boss", new Vector3(200, 0, 100), "Welcome to Vice City!");
        SpawnNPC("Officer", "Police", new Vector3(250, 0, 250), "Freeze!");
        SpawnNPC("Mechanic", "Vendor", new Vector3(150, 0, 200), "Need a repair?");
        SpawnNPC("Bartender", "Vendor", new Vector3(200, 0, 100), "What can I get you?");
    }

    private void SpawnNPC(string name, string role, Vector3 position, string greeting)
    {
        NPC npc = new NPC
        {
            npcId = System.Guid.NewGuid().ToString(),
            npcName = name,
            role = role,
            position = position,
            greeting = greeting,
            isAlive = true
        };

        npcs.Add(npc.npcId, npc);
        Debug.Log($"[NPCManager] NPC spawned: {name} ({role})");
    }

    private void LoadQuests()
    {
        availableQuests.Add("DeliveryJob", new Quest
        {
            questId = "quest_delivery",
            questName = "Delivery Job",
            description = "Deliver packages across the city",
            reward = 500,
            difficulty = "Easy"
        });

        availableQuests.Add("Escort", new Quest
        {
            questId = "quest_escort",
            questName = "Escort Mission",
            description = "Protect a VIP and escort them safely",
            reward = 1000,
            difficulty = "Hard"
        });

        availableQuests.Add("Investigation", new Quest
        {
            questId = "quest_investigation",
            questName = "Investigation",
            description = "Investigate criminal activity",
            reward = 750,
            difficulty = "Medium"
        });
    }

    public void InteractWithNPC(string npcId)
    {
        if (npcs.ContainsKey(npcId))
        {
            NPC npc = npcs[npcId];
            Debug.Log($"[NPCManager] Interacting with {npc.npcName}: '{npc.greeting}'");
            // Show dialogue UI
        }
    }

    public void AcceptQuest(string questName)
    {
        if (availableQuests.ContainsKey(questName))
        {
            Quest quest = availableQuests[questName];
            Debug.Log($"[NPCManager] Quest accepted: {quest.questName}");
        }
    }

    public void CompleteQuest(string questName)
    {
        if (availableQuests.ContainsKey(questName))
        {
            Quest quest = availableQuests[questName];
            PlayerManager.Instance.AddMoney(quest.reward);
            PlayerManager.Instance.AddExperience(quest.reward / 2);
            Debug.Log($"[NPCManager] Quest completed: {quest.questName} | Reward: ${quest.reward}");
        }
    }

    public Dictionary<string, NPC> GetNPCs() => npcs;
    public Dictionary<string, Quest> GetAvailableQuests() => availableQuests;
}

[System.Serializable]
public class NPC
{
    public string npcId;
    public string npcName;
    public string role;
    public Vector3 position;
    public string greeting;
    public bool isAlive;
}

[System.Serializable]
public class Quest
{
    public string questId;
    public string questName;
    public string description;
    public int reward;
    public string difficulty;
}
