using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="New Shop", menuName = "Shop")]
public class ShopContainer : ScriptableObject
{
    public List<ShopItem> itemsForSale = new();
}

[System.Serializable]
public class ShopItem
{
    public Item item;
    public int price;
    public int count;
    public bool unlimited;
}