using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages player properties and real estate
/// </summary>
public class PropertyManager : MonoBehaviour
{
    public static PropertyManager Instance { get; private set; }

    private Dictionary<string, Property> availableProperties = new Dictionary<string, Property>();
    private Dictionary<string, Property> playerProperties = new Dictionary<string, Property>();

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[PropertyManager] Initializing Property System");
        LoadAvailableProperties();
    }

    private void LoadAvailableProperties()
    {
        availableProperties.Add("Beach House 1", new Property
        {
            propertyId = "prop_beach_1",
            propertyName = "Beach House 1",
            location = new Vector3(50, 0, 50),
            price = 100000,
            bedrooms = 3,
            bathrooms = 2,
            garage = true
        });

        availableProperties.Add("Downtown Penthouse", new Property
        {
            propertyId = "prop_downtown_1",
            propertyName = "Downtown Penthouse",
            location = new Vector3(250, 20, 250),
            price = 250000,
            bedrooms = 4,
            bathrooms = 3,
            garage = true
        });

        availableProperties.Add("Starfish Island Mansion", new Property
        {
            propertyId = "prop_starfish_1",
            propertyName = "Starfish Island Mansion",
            location = new Vector3(-300, 5, -200),
            price = 500000,
            bedrooms = 6,
            bathrooms = 5,
            garage = true
        });

        Debug.Log($"[PropertyManager] Loaded {availableProperties.Count} available properties");
    }

    public bool PurchaseProperty(string propertyName)
    {
        if (availableProperties.ContainsKey(propertyName))
        {
            Property property = availableProperties[propertyName];
            PlayerData playerData = PlayerManager.Instance.GetPlayerData();

            if (playerData.money >= property.price)
            {
                PlayerManager.Instance.RemoveMoney(property.price);
                playerProperties.Add(property.propertyId, property);
                availableProperties.Remove(propertyName);
                Debug.Log($"[PropertyManager] Property purchased: {propertyName}");
                return true;
            }
            else
            {
                Debug.LogWarning("[PropertyManager] Insufficient funds to purchase property");
                return false;
            }
        }
        return false;
    }

    public void EnterProperty(string propertyId)
    {
        if (playerProperties.ContainsKey(propertyId))
        {
            Property property = playerProperties[propertyId];
            Debug.Log($"[PropertyManager] Entered property: {property.propertyName}");
            // Load interior scene or UI
        }
    }

    public void SellProperty(string propertyId)
    {
        if (playerProperties.ContainsKey(propertyId))
        {
            Property property = playerProperties[propertyId];
            int sellPrice = (int)(property.price * 0.8f); // Sell at 80% of original price
            PlayerManager.Instance.AddMoney(sellPrice);
            playerProperties.Remove(propertyId);
            availableProperties.Add(property.propertyName, property);
            Debug.Log($"[PropertyManager] Property sold: {property.propertyName} for ${sellPrice}");
        }
    }

    public Dictionary<string, Property> GetAvailableProperties() => availableProperties;
    public Dictionary<string, Property> GetPlayerProperties() => playerProperties;
}

[System.Serializable]
public class Property
{
    public string propertyId;
    public string propertyName;
    public Vector3 location;
    public int price;
    public int bedrooms;
    public int bathrooms;
    public bool garage;
}
