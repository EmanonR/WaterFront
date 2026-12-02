using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SequenceStep
{
    public StepType stepType; 
    public List<Dialogue> dialogue = new();
    public Quest quest;
    public float waitSeconds;
    public int loadSceneInd;

    public enum StepType
    {
        Dialogue,
        GiveQuest,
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
}