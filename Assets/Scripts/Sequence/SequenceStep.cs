using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SequenceStep
{
    public StepType stepType; 
    public List<Dialogue> dialogue = new();
    public List<ChoiceOption> choices = new();
    public float waitSeconds;
    public float timeSkipped;
    public int loadSceneInd;

    public Item item;
    public FishSize itemSize;
    public int itemAmount;

    public Quest quest;
    public Sequence questTurnInSuccess;
    public Sequence questTurnInFail;
    public ShopContainer shop; 
    
    public Sprite cgSprite;

    public enum StepType
    {
        Dialogue,
        Choice,
        GiveQuest,
        TurnInQuest,
        StartClock,
        StopClock,
        Wait,
        LoadScene,
        AddTime,
        GiveItem,
        TakeItem,
        EndGame,
        OpenShop,
        ShowCG,
        HideCG
    }


    [System.Serializable]
    public class Dialogue
    {
        public Speaker speaker;
        [TextArea(2, 5)]
        public List<string> lines = new();
    }

    [System.Serializable]
    public class ChoiceOption
    {
        public string text;
        public Sequence next;
    }
}