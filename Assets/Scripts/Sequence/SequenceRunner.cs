using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SequenceRunner : MonoBehaviour
{
    public static SequenceRunner Instance;
    public bool isRunning { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void Play(Sequence sequence)
    {
        if (sequence == null)
            return;

        if (isRunning)
            return;

        isRunning = true;
        StartCoroutine(RunSequence(sequence));
    }

    IEnumerator RunSequence(Sequence sequence)
    {
        foreach (var step in sequence.steps)
        {
            yield return RunStep(step);
        }

        isRunning = false;
    }

    IEnumerator RunStep(SequenceStep step)
    {

        switch (step.stepType)
        {
            case SequenceStep.StepType.Dialogue:
                DialogueManager.StartDialogue(step.dialogue);
                yield return new WaitUntil(() => !DialogueManager.inDialogue);
                break;
            case SequenceStep.StepType.Choice:
                DialogueManager.DisplayChoices(step.choices);
                break;
            case SequenceStep.StepType.GiveQuest:
                QuestManager.Instance.AddQuest(step.quest);
                break;
            case SequenceStep.StepType.StartClock:
                TimeManager.Instance.ResumeTime();
                break;
            case SequenceStep.StepType.StopClock:
                TimeManager.Instance.StopTime();
                break;
            case SequenceStep.StepType.Wait:
                yield return new WaitForSeconds(step.waitSeconds);
                break;
            case SequenceStep.StepType.LoadScene:
                SceneManager.LoadScene(step.loadSceneInd);
                break;
            default:
                break;
        }
    }
}