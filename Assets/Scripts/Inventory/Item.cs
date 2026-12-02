using UnityEngine;

public abstract class Item : ScriptableObject
{
    public string DisplayName;
    public Sprite sprite;

    public bool stackable;
}
