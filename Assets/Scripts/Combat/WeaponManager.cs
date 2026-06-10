using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages weapons and combat system
/// </summary>
public class WeaponManager : MonoBehaviour
{
    public static WeaponManager Instance { get; private set; }

    private Dictionary<string, Weapon> playerWeapons = new Dictionary<string, Weapon>();
    private Dictionary<string, WeaponTemplate> weaponTemplates = new Dictionary<string, WeaponTemplate>();
    private Weapon currentWeapon;

    private void OnEnable()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    public void Initialize()
    {
        Debug.Log("[WeaponManager] Initializing Weapon System");
        LoadWeaponTemplates();
    }

    private void LoadWeaponTemplates()
    {
        weaponTemplates.Add("Pistol", new WeaponTemplate
        {
            weaponName = "Pistol",
            damage = 25,
            fireRate = 10,
            ammoCapacity = 30,
            price = 500
        });

        weaponTemplates.Add("Shotgun", new WeaponTemplate
        {
            weaponName = "Shotgun",
            damage = 60,
            fireRate = 5,
            ammoCapacity = 20,
            price = 1500
        });

        weaponTemplates.Add("AK47", new WeaponTemplate
        {
            weaponName = "AK47",
            damage = 35,
            fireRate = 15,
            ammoCapacity = 100,
            price = 2500
        });

        weaponTemplates.Add("Sniper Rifle", new WeaponTemplate
        {
            weaponName = "Sniper Rifle",
            damage = 100,
            fireRate = 2,
            ammoCapacity = 10,
            price = 3000
        });

        Debug.Log($"[WeaponManager] Loaded {weaponTemplates.Count} weapon templates");
    }

    public void PurchaseWeapon(string weaponName)
    {
        if (weaponTemplates.ContainsKey(weaponName))
        {
            WeaponTemplate template = weaponTemplates[weaponName];
            PlayerData playerData = PlayerManager.Instance.GetPlayerData();

            if (playerData.money >= template.price)
            {
                PlayerManager.Instance.RemoveMoney(template.price);

                Weapon newWeapon = new Weapon
                {
                    weaponId = System.Guid.NewGuid().ToString(),
                    weaponName = weaponName,
                    damage = template.damage,
                    fireRate = template.fireRate,
                    ammo = template.ammoCapacity,
                    maxAmmo = template.ammoCapacity
                };

                playerWeapons.Add(newWeapon.weaponId, newWeapon);
                Debug.Log($"[WeaponManager] Weapon purchased: {weaponName}");
            }
            else
            {
                Debug.LogWarning("[WeaponManager] Insufficient funds to purchase weapon");
            }
        }
    }

    public void EquipWeapon(string weaponId)
    {
        if (playerWeapons.ContainsKey(weaponId))
        {
            currentWeapon = playerWeapons[weaponId];
            Debug.Log($"[WeaponManager] Equipped weapon: {currentWeapon.weaponName}");
        }
    }

    public void Fire(Vector3 targetPosition)
    {
        if (currentWeapon != null && currentWeapon.ammo > 0)
        {
            currentWeapon.ammo--;
            Debug.Log($"[WeaponManager] Fired {currentWeapon.weaponName} | Ammo: {currentWeapon.ammo}");
            
            // Cast ray to detect hits
            Ray ray = new Ray(PlayerManager.Instance.GetPlayerCharacter().transform.position, targetPosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit, 100f))
            {
                Debug.Log($"[WeaponManager] Hit: {hit.collider.name}");
                // Apply damage to target
            }
        }
        else
        {
            Debug.LogWarning("[WeaponManager] Out of ammo or no weapon equipped");
        }
    }

    public void ReloadWeapon()
    {
        if (currentWeapon != null)
        {
            currentWeapon.ammo = currentWeapon.maxAmmo;
            Debug.Log($"[WeaponManager] Reloaded {currentWeapon.weaponName}");
        }
    }

    public Dictionary<string, Weapon> GetPlayerWeapons() => playerWeapons;
    public Weapon GetCurrentWeapon() => currentWeapon;
}

[System.Serializable]
public class Weapon
{
    public string weaponId;
    public string weaponName;
    public int damage;
    public int fireRate;
    public int ammo;
    public int maxAmmo;
}

[System.Serializable]
public class WeaponTemplate
{
    public string weaponName;
    public int damage;
    public int fireRate;
    public int ammoCapacity;
    public int price;
}
