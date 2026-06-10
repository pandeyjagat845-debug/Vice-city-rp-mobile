using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the Vice City map with zones, POIs, and locations
/// </summary>
public class MapManager : MonoBehaviour
{
    public static MapManager Instance { get; private set; }

    private Dictionary<string, Zone> zones = new Dictionary<string, Zone>();
    private Dictionary<string, PointOfInterest> pointsOfInterest = new Dictionary<string, PointOfInterest>();
    private RectTransform minimapUI;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[MapManager] Initializing Vice City Map");
        LoadZones();
        LoadPointsOfInterest();
        InitializeMinimap();
    }

    private void LoadZones()
    {
        zones.Add("Ocean Beach", new Zone { name = "Ocean Beach", position = new Vector3(0, 0, 0), size = 500 });
        zones.Add("Downtown", new Zone { name = "Downtown", position = new Vector3(200, 0, 200), size = 400 });
        zones.Add("Little Haiti", new Zone { name = "Little Haiti", position = new Vector3(-200, 0, 200), size = 350 });
        zones.Add("Vice Point", new Zone { name = "Vice Point", position = new Vector3(150, 0, -150), size = 300 });
        zones.Add("Starfish Island", new Zone { name = "Starfish Island", position = new Vector3(-300, 0, -200), size = 250 });
        zones.Add("Prawn Island", new Zone { name = "Prawn Island", position = new Vector3(300, 0, -300), size = 280 });
        zones.Add("Washington Beach", new Zone { name = "Washington Beach", position = new Vector3(0, 0, 300), size = 400 });

        Debug.Log($"[MapManager] Loaded {zones.Count} zones");
    }

    private void LoadPointsOfInterest()
    {
        // Police Stations
        pointsOfInterest.Add("PD_Downtown", new PointOfInterest
        {
            name = "Downtown Police Station",
            position = new Vector3(250, 0, 250),
            type = POIType.PoliceStation
        });

        // Hospitals
        pointsOfInterest.Add("Hospital_Downtown", new PointOfInterest
        {
            name = "Vice Hospital",
            position = new Vector3(-100, 0, 100),
            type = POIType.Hospital
        });

        // Garages
        pointsOfInterest.Add("Garage_Downtown", new PointOfInterest
        {
            name = "Downtown Garage",
            position = new Vector3(200, 0, 150),
            type = POIType.Garage
        });

        // Shops
        pointsOfInterest.Add("Shop_Beach", new PointOfInterest
        {
            name = "Beach Shop",
            position = new Vector3(50, 0, 50),
            type = POIType.Shop
        });

        // Bars/Clubs
        pointsOfInterest.Add("Club_Downtown", new PointOfInterest
        {
            name = "Malibu Club",
            position = new Vector3(200, 0, 100),
            type = POIType.Entertainment
        });

        Debug.Log($"[MapManager] Loaded {pointsOfInterest.Count} points of interest");
    }

    private void InitializeMinimap()
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas != null)
        {
            GameObject minimapGO = new GameObject("Minimap");
            minimapUI = minimapGO.AddComponent<RectTransform>();
            minimapUI.SetParent(canvas.transform, false);
            minimapUI.anchoredPosition = new Vector2(-150, -150);
            minimapUI.sizeDelta = new Vector2(300, 300);
            
            Image minimapImage = minimapGO.AddComponent<Image>();
            minimapImage.color = new Color(0, 0, 0, 0.7f);
        }
    }

    public Zone GetZone(string zoneName)
    {
        return zones.ContainsKey(zoneName) ? zones[zoneName] : null;
    }

    public PointOfInterest GetPOI(string poiName)
    {
        return pointsOfInterest.ContainsKey(poiName) ? pointsOfInterest[poiName] : null;
    }

    public Dictionary<string, Zone> GetAllZones() => zones;
    public Dictionary<string, PointOfInterest> GetAllPOIs() => pointsOfInterest;

    public string GetCurrentZone(Vector3 playerPosition)
    {
        foreach (var zone in zones.Values)
        {
            if (Vector3.Distance(playerPosition, zone.position) <= zone.size / 2)
                return zone.name;
        }
        return "Unknown";
    }
}

public enum POIType
{
    PoliceStation,
    Hospital,
    Garage,
    Shop,
    Entertainment,
    Housing,
    Business,
    SpawnPoint
}

[System.Serializable]
public class Zone
{
    public string name;
    public Vector3 position;
    public float size;
}

[System.Serializable]
public class PointOfInterest
{
    public string name;
    public Vector3 position;
    public POIType type;
}
