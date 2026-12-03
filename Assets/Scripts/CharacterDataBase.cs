using System.Collections.Generic;
using UnityEngine;

public static class CharacterDataBase
{
    static readonly Dictionary<Speaker, CharacterData> characters = new()
{
    { Speaker.MC,     new CharacterData(new Color32(255,143,184,255), Color.white) },
    { Speaker.Senpai, new CharacterData(new Color32(140,180,255,255), Color.white) },
    { Speaker.Rival, new CharacterData(new Color32(140,180,255,255), Color.white) },
};


    public static CharacterData Get(Speaker id)
    {
        return characters.TryGetValue(id, out var c) ? c : null;
    }
}

public enum Speaker { None, MC, Senpai, Rival }   // only ever add at the end

[System.Serializable]
public class CharacterData
{
    public string displayName;
    public Color32 nameColor;
    public Color32 spokenColor;

    public CharacterData(Color32 nameColor, Color32 spokenColor, string displayName = "")
    {
        this.nameColor = nameColor;
        this.spokenColor = spokenColor;
        this.displayName = displayName;
    }
}
