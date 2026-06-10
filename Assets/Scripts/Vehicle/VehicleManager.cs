using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages vehicle spawning, driving, and customization
/// </summary>
public class VehicleManager : MonoBehaviour
{
    public static VehicleManager Instance { get; private set; }

    private Dictionary<string, VehicleData> playerVehicles = new Dictionary<string, VehicleData>();
    private Dictionary<string, VehicleTemplate> vehicleTemplates = new Dictionary<string, VehicleTemplate>();
    private GameObject currentVehicle;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[VehicleManager] Initializing Vehicle System");
        LoadVehicleTemplates();
    }

    private void LoadVehicleTemplates()
    {
        vehicleTemplates.Add("Infernus", new VehicleTemplate
        {
            modelName = "Infernus",
            maxSpeed = 240,
            acceleration = 8.5f,
            handling = 7.5f,
            price = 50000
        });

        vehicleTemplates.Add("Banshee", new VehicleTemplate
        {
            modelName = "Banshee",
            maxSpeed = 215,
            acceleration = 9f,
            handling = 8f,
            price = 45000
        });

        vehicleTemplates.Add("Taxi", new VehicleTemplate
        {
            modelName = "Taxi",
            maxSpeed = 160,
            acceleration = 6.5f,
            handling = 6f,
            price = 5000
        });

        vehicleTemplates.Add("Police", new VehicleTemplate
        {
            modelName = "Police",
            maxSpeed = 190,
            acceleration = 7.5f,
            handling = 7.8f,
            price = 0
        });

        Debug.Log($"[VehicleManager] Loaded {vehicleTemplates.Count} vehicle templates");
    }

    public void PurchaseVehicle(string modelName)
    {
        if (vehicleTemplates.ContainsKey(modelName))
        {
            VehicleTemplate template = vehicleTemplates[modelName];
            PlayerData playerData = PlayerManager.Instance.GetPlayerData();

            if (playerData.money >= template.price)
            {
                PlayerManager.Instance.RemoveMoney(template.price);
                
                VehicleData newVehicle = new VehicleData
                {
                    vehicleId = System.Guid.NewGuid().ToString(),
                    modelName = modelName,
                    color = Random.ColorHSV(),
                    health = 100,
                    fuelLevel = 100,
                    mileage = 0,
                    purchasedAt = System.DateTime.Now.ToString()
                };

                playerVehicles.Add(newVehicle.vehicleId, newVehicle);
                Debug.Log($"[VehicleManager] Vehicle purchased: {modelName}");
            }
            else
            {
                Debug.LogWarning("[VehicleManager] Insufficient funds to purchase vehicle");
            }
        }
    }

    public void SpawnVehicle(string vehicleId, Vector3 position)
    {
        if (playerVehicles.ContainsKey(vehicleId))
        {
            VehicleData vehicleData = playerVehicles[vehicleId];
            
            // Instantiate vehicle prefab
            GameObject vehiclePrefab = Resources.Load<GameObject>($"Prefabs/Vehicles/{vehicleData.modelName}");
            if (vehiclePrefab != null)
            {
                currentVehicle = Instantiate(vehiclePrefab, position, Quaternion.identity);
                VehicleController controller = currentVehicle.GetComponent<VehicleController>();
                if (controller != null)
                {
                    controller.Initialize(vehicleData);
                }
                Debug.Log($"[VehicleManager] Vehicle spawned: {vehicleData.modelName}");
            }
        }
    }

    public void CustomizeVehicle(string vehicleId, Color newColor, int upgrades = 0)
    {
        if (playerVehicles.ContainsKey(vehicleId))
        {
            VehicleData vehicle = playerVehicles[vehicleId];
            vehicle.color = newColor;
            vehicle.upgrades = upgrades;
            Debug.Log($"[VehicleManager] Vehicle customized: {vehicleId}");
        }
    }

    public void RepairVehicle(string vehicleId)
    {
        if (playerVehicles.ContainsKey(vehicleId))
        {
            playerVehicles[vehicleId].health = 100;
            Debug.Log($"[VehicleManager] Vehicle repaired: {vehicleId}");
        }
    }

    public Dictionary<string, VehicleData> GetPlayerVehicles() => playerVehicles;
    public GameObject GetCurrentVehicle() => currentVehicle;
}

[System.Serializable]
public class VehicleData
{
    public string vehicleId;
    public string modelName;
    public Color color;
    public int health;
    public int fuelLevel;
    public int mileage;
    public int upgrades;
    public string purchasedAt;
}

[System.Serializable]
public class VehicleTemplate
{
    public string modelName;
    public float maxSpeed;
    public float acceleration;
    public float handling;
    public int price;
}
