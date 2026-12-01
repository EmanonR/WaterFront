using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Quest", menuName = "Quest")]
public class Quest : ScriptableObject
{
    public string displayName;
    public string description;
    public Sprite icon;
    public List<Item> requireItems;
}
