using UnityEngine;
using UnityEngine.Events;

// Step 4: lightweight inventory/ammo foundation (not a full loot UI yet).
[System.Serializable]
public class InventorySlot
{
    public string itemName;
    public int amount;
}

public class SimpleInventory : MonoBehaviour
{
    public InventorySlot[] slots = new InventorySlot[8];
    public UnityEvent onInventoryChanged;

    void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
            if (slots[i] == null) slots[i] = new InventorySlot();
    }

    public bool AddItem(string itemName, int amount, int maxPerSlot = 99)
    {
        if (string.IsNullOrWhiteSpace(itemName) || amount <= 0) return false;

        // First stack into an existing matching slot.
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].itemName == itemName && slots[i].amount < maxPerSlot)
            {
                int added = Mathf.Min(amount, maxPerSlot - slots[i].amount);
                slots[i].amount += added;
                amount -= added;
                if (amount <= 0) { onInventoryChanged?.Invoke(); return true; }
            }
        }

        // Then use empty slots.
        for (int i = 0; i < slots.Length; i++)
        {
            if (string.IsNullOrEmpty(slots[i].itemName))
            {
                int added = Mathf.Min(amount, maxPerSlot);
                slots[i].itemName = itemName;
                slots[i].amount = added;
                amount -= added;
                if (amount <= 0) { onInventoryChanged?.Invoke(); return true; }
            }
        }

        onInventoryChanged?.Invoke();
        return false; // Some or all items did not fit.
    }

    public bool RemoveItem(string itemName, int amount)
    {
        if (amount <= 0) return false;
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i].itemName != itemName || slots[i].amount < amount) continue;
            slots[i].amount -= amount;
            if (slots[i].amount == 0) slots[i].itemName = "";
            onInventoryChanged?.Invoke();
            return true;
        }
        return false;
    }

    public int CountItem(string itemName)
    {
        int total = 0;
        foreach (InventorySlot slot in slots)
            if (slot != null && slot.itemName == itemName) total += slot.amount;
        return total;
    }
}
