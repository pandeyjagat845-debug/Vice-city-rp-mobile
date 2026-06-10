using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages game economy, jobs, and businesses
/// </summary>
public class EconomyManager : MonoBehaviour
{
    public static EconomyManager Instance { get; private set; }

    private Dictionary<string, Job> availableJobs = new Dictionary<string, Job>();
    private Dictionary<string, Business> businesses = new Dictionary<string, Business>();
    private List<MarketPrice> marketPrices = new List<MarketPrice>();

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[EconomyManager] Initializing Economy System");
        LoadJobs();
        LoadBusinesses();
        InitializeMarketPrices();
    }

    private void LoadJobs()
    {
        availableJobs.Add("Taxi Driver", new Job
        {
            jobId = "job_taxi",
            jobName = "Taxi Driver",
            salary = 50,
            requirements = "None",
            description = "Transport passengers around the city"
        });

        availableJobs.Add("Police Officer", new Job
        {
            jobId = "job_police",
            jobName = "Police Officer",
            salary = 80,
            requirements = "Clean record",
            description = "Maintain law and order"
        });

        availableJobs.Add("Truck Driver", new Job
        {
            jobId = "job_truck",
            jobName = "Truck Driver",
            salary = 60,
            requirements = "Truck License",
            description = "Deliver cargo across the city"
        });

        availableJobs.Add("Mechanic", new Job
        {
            jobId = "job_mechanic",
            jobName = "Mechanic",
            salary = 75,
            requirements = "Mechanical skill",
            description = "Repair vehicles"
        });

        Debug.Log($"[EconomyManager] Loaded {availableJobs.Count} jobs");
    }

    private void LoadBusinesses()
    {
        businesses.Add("Club Downtown", new Business
        {
            businessId = "biz_club",
            businessName = "Malibu Club",
            businessType = "Entertainment",
            price = 50000,
            dailyIncome = 500,
            location = new Vector3(200, 0, 100)
        });

        businesses.Add("Clothes Shop", new Business
        {
            businessId = "biz_clothes",
            businessName = "Gina's Boutique",
            businessType = "Retail",
            price = 30000,
            dailyIncome = 300,
            location = new Vector3(100, 0, 50)
        });

        businesses.Add("Car Dealership", new Business
        {
            businessId = "biz_cars",
            businessName = "Sunshine Auto",
            businessType = "Automotive",
            price = 75000,
            dailyIncome = 800,
            location = new Vector3(150, 0, 200)
        });

        Debug.Log($"[EconomyManager] Loaded {businesses.Count} businesses");
    }

    private void InitializeMarketPrices()
    {
        marketPrices.Add(new MarketPrice { itemName = "Health Pack", price = 100 });
        marketPrices.Add(new MarketPrice { itemName = "Armor", price = 150 });
        marketPrices.Add(new MarketPrice { itemName = "Weapon", price = 500 });
        marketPrices.Add(new MarketPrice { itemName = "Car", price = 5000 });
    }

    public Job GetJob(string jobName)
    {
        return availableJobs.ContainsKey(jobName) ? availableJobs[jobName] : null;
    }

    public Business GetBusiness(string businessName)
    {
        return businesses.ContainsKey(businessName) ? businesses[businessName] : null;
    }

    public void CompleteJob(string jobName, int multiplier = 1)
    {
        if (availableJobs.ContainsKey(jobName))
        {
            Job job = availableJobs[jobName];
            int reward = job.salary * multiplier;
            PlayerManager.Instance.AddMoney(reward);
            Debug.Log($"[EconomyManager] Job '{jobName}' completed. Reward: ${reward}");
        }
    }

    public bool PurchaseBusiness(string businessName)
    {
        if (businesses.ContainsKey(businessName))
        {
            Business business = businesses[businessName];
            PlayerData playerData = PlayerManager.Instance.GetPlayerData();

            if (playerData.money >= business.price)
            {
                PlayerManager.Instance.RemoveMoney(business.price);
                Debug.Log($"[EconomyManager] Business '{businessName}' purchased!");
                return true;
            }
            else
            {
                Debug.LogWarning("[EconomyManager] Insufficient funds to purchase business");
                return false;
            }
        }
        return false;
    }

    public int GetItemPrice(string itemName)
    {
        foreach (var price in marketPrices)
        {
            if (price.itemName == itemName)
                return price.price;
        }
        return 0;
    }

    public Dictionary<string, Job> GetAllJobs() => availableJobs;
    public Dictionary<string, Business> GetAllBusinesses() => businesses;
}

[System.Serializable]
public class Job
{
    public string jobId;
    public string jobName;
    public int salary;
    public string requirements;
    public string description;
}

[System.Serializable]
public class Business
{
    public string businessId;
    public string businessName;
    public string businessType;
    public int price;
    public int dailyIncome;
    public Vector3 location;
}

[System.Serializable]
public class MarketPrice
{
    public string itemName;
    public int price;
}
