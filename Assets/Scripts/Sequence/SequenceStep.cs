[System.Serializable]
public class SequenceStep
{
    public StepType stepType;
    public Conversation conversation;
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
}