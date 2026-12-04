using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [System.NonSerialized]
    public InventoryItem baitSlot;
    public List<InventoryItem> items = new();
    public int inventoryLimit = 8;

    public static event Action OnBaitChanged;

    public static Inventory Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public Bait GetBait()
    {
        return baitSlot?.item as Bait;
    }

    public void EquipBait(InventoryItem bait)
    {
        if (bait.item is not Bait)
            return;

        RemoveItem(bait);

        if (baitSlot != null)
            AddItem(baitSlot);

        baitSlot = bait;
        OnBaitChanged?.Invoke();
    }

    public void UnEquipBait()
    {
        if (baitSlot == null)
            return;

        if (items.Count < inventoryLimit || FindItem(baitSlot) != null)
        {
            AddItem(baitSlot);
            baitSlot = null;
            OnBaitChanged?.Invoke();
        }
    }

    public void UseBait()
    {
        if (baitSlot == null)
            return;

        baitSlot.count--;

        if (baitSlot.count <= 0)
        {
            baitSlot = null;
            OnBaitChanged?.Invoke();
        }
    }

    public int GetInventoryEmptyCount()
    {
        return inventoryLimit - items.Count;
    }

    public InventoryItem FindItem(InventoryItem item)
    {
        InventoryItem existing = null;
        foreach (var i in items)
        {
            if (i.item == item.item)
            {
                existing = i;
                break;
            }
        }

        return existing;
    }

    public void AddItem(InventoryItem item)
    {
        if (item.item.stackable)
        {
            InventoryItem existing = FindItem(item);

            if (existing != null)
            {
                existing.count += item.count;
                return;
            }
        }

        if (items.Count >= inventoryLimit) 
        {
            return;
        }
        items.Add(item);
    }

    public void RemoveItem(InventoryItem item)
    {
        items.Remove(item);
    }

    public bool TryRemoveItem(Item template)
    {
        foreach (InventoryItem item in items)
        {
            if (item.item == template)
            {
                item.count--;
                if (item.count <= 0)
                    RemoveItem(item);
                return true;
            }
        }
        return false;
    }

    public int CountOf(Item template)
    {
        int total = 0;
        foreach (InventoryItem item in items)
        {
            if (item.item == template)
                total += item.count;
        }
        return total;
    }

    public bool HasItem(Item template)
    {
        foreach (InventoryItem item in items)
        {
            if (item.item == template)
                return true;
        }

        return false;
    }

    public List<InventoryItem> GetAmount(Item template)
    {
        List<InventoryItem> list = new();

        foreach(InventoryItem item in items)
        {
            if (item.item == template)
                list.Add(item);
        }

        return list;
    }
}
