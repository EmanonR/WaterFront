using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SequenceStep
{
    public StepType stepType; 
    public List<Dialogue> dialogue = new();
    public List<ChoiceOption> choices = new();
    public float waitSeconds;
    public int loadSceneInd;

    public Quest quest;
    public Sequence questTurnInSuccess;
    public Sequence questTurnInFail;

    public enum StepType
    {
        Dialogue,
        Choice,
        GiveQuest,
        TurnInQuest,
        StartClock,
        StopClock,
        Wait,
        LoadScene
    }


    [System.Serializable]
    public class Dialogue
    {
        public string speakerName;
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