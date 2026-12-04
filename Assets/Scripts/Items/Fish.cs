using UnityEngine;
using System.Collections.Generic;

public enum Rarity {  Junk, Common, Uncommon, Rare, Legendary }

[CreateAssetMenu(menuName = "Item/Fish", fileName = "New Fish")]
public class Fish : Item
{
    public List<Bait> baits;
    public Rarity rarity;
    public int baseValue = 10;
    public float pullStrength = 1f;
    public float agressiveness = 1f;
}
