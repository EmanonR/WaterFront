using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopRunner : MonoBehaviour
{
    public static bool inShop;

    Dictionary<ShopContainer, List<ShopItem>> stock = new();
    List<ShopItem> currentStock;

    public static event Action<ShopContainer, List<ShopItem>> OnShopOpened;
    public static event Action OnShopClosed;
    public static event Action OnShopChanged;
    public static ShopRunner Instance;


    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void OpenShop(ShopContainer shop)
    {
        if (!stock.ContainsKey(shop))
        {
            List<ShopItem> copy = new();
            foreach (ShopItem s in shop.itemsForSale)
            {
                copy.Add(new ShopItem
                {
                    item = s.item,
                    price = s.price,
                    count = s.count,
                    unlimited = s.unlimited
                });
            }
            stock.Add(shop, copy);
        }

        inShop = true;

        currentStock = stock[shop];

        OnShopOpened?.Invoke(shop, stock[shop]);
    }
    public void CloseShop()
    {
        inShop = false;
        OnShopClosed?.Invoke();
    }

    public bool TryBuy(ShopItem entry)
    {
        if (!entry.unlimited && entry.count <= 0)
            return false;

        InventoryItem newItem = new(entry.item, FishSize.Tiny);

        bool stacks = entry.item.stackable && Inventory.Instance.FindItem(newItem) != null;
        if (!stacks && Inventory.Instance.GetInventoryEmptyCount() <= 0)
            return false;

        if (!PlayerStats.RemoveMoney(entry.price))
            return false;

        Inventory.Instance.AddItem(newItem);
        if (!entry.unlimited) entry.count--;

        OnShopChanged?.Invoke();
        return true;
    }

    public void Sell(InventoryItem item)
    {
        PlayerStats.AddMoney(item.GetValue());
        Inventory.Instance.RemoveItem(item);
        OnShopChanged?.Invoke();
    }
}
