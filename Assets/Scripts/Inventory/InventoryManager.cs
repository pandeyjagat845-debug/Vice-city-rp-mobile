using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages player inventory and items
/// </summary>
public class InventoryManager : MonoBehaviour
{
    private List<InventoryItem> inventory = new List<InventoryItem>();
    private int maxSlots = 20;

    public void AddItem(string itemName, int quantity = 1, int itemValue = 0)
    {
        // Check if item already exists
        InventoryItem existingItem = inventory.Find(item => item.itemName == itemName);

        if (existingItem != null)
        {
            existingItem.quantity += quantity;
            Debug.Log($"[Inventory] Added {quantity} of {itemName}");
        }
        else if (inventory.Count < maxSlots)
        {
            inventory.Add(new InventoryItem
            {
                itemId = System.Guid.NewGuid().ToString(),
                itemName = itemName,
                quantity = quantity,
                itemValue = itemValue,
                addedAt = System.DateTime.Now.ToString()
            });
            Debug.Log($"[Inventory] New item added: {itemName}");
        }
        else
        {
            Debug.LogWarning("[Inventory] Inventory is full!");
        }
    }

    public void RemoveItem(string itemName, int quantity = 1)
    {
        InventoryItem item = inventory.Find(i => i.itemName == itemName);

        if (item != null)
        {
            item.quantity -= quantity;
            if (item.quantity <= 0)
            {
                inventory.Remove(item);
            }
            Debug.Log($"[Inventory] Removed {quantity} of {itemName}");
        }
    }

    public int GetItemQuantity(string itemName)
    {
        InventoryItem item = inventory.Find(i => i.itemName == itemName);
        return item != null ? item.quantity : 0;
    }

    public bool HasItem(string itemName)
    {
        return inventory.Exists(item => item.itemName == itemName);
    }

    public List<InventoryItem> GetAllItems() => inventory;

    public void ClearInventory()
    {
        inventory.Clear();
        Debug.Log("[Inventory] Inventory cleared");
    }
}

[System.Serializable]
public class InventoryItem
{
    public string itemId;
    public string itemName;
    public int quantity;
    public int itemValue;
    public string addedAt;
}
