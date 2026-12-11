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

        if (GameManager.Instance.gameState != GameState.FreeRoam)
            return;

        GameManager.Instance.SetState(GameState.Dialogue);
        isRunning = true;
        StartCoroutine(RunSequence(sequence));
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
                yield return new WaitUntil(() => DialogueManager.chosenIndex != -1);

                Sequence next = step.choices[DialogueManager.chosenIndex].next;
                if (next != null)
                    yield return RunSteps(next);
                break;

            case SequenceStep.StepType.GiveQuest:
                QuestManager.Instance.AddQuest(step.quest);
                break;

            case SequenceStep.StepType.TurnInQuest:
                bool success = QuestManager.Instance.TryTurnIn(step.quest);

                if (success)
                {
                    if (step.questTurnInSuccess != null)
                        yield return RunSteps(step.questTurnInSuccess);
                }
                else
                {
                    if (step.questTurnInFail != null)
                        yield return RunSteps(step.questTurnInFail);
                }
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

            case SequenceStep.StepType.AddTime:
                TimeManager.Instance.AddTime(step.timeSkipped);
                break;

            case SequenceStep.StepType.GiveItem:
                for (int i = 0; i < step.itemAmount; i++)
                {
                    Inventory.Instance.AddItem(new (step.item, step.itemSize));
                }
                break;

            case SequenceStep.StepType.TakeItem:
                for (int i = 0; i < step.itemAmount; i++)
                {
                    Inventory.Instance.TryRemoveItem(step.item);
                }
                break;

            case SequenceStep.StepType.EndGame:
                GameManager.Instance.SetState(GameState.Ended);
                SceneManager.LoadScene(0);
                GameManager.Instance.DestroyMe();
                break;

            case SequenceStep.StepType.OpenShop:
                ShopRunner.Instance.OpenShop(step.shop);
                yield return new WaitUntil(() => !ShopRunner.inShop);
                break;

            case SequenceStep.StepType.ShowCG:
                CGUI.Instace.Show(step.cgSprite);
                break;

            case SequenceStep.StepType.HideCG:
                CGUI.Instace.Hide();
                break;

            default:
                break;
        }
    }

    IEnumerator RunSequence(Sequence sequence)
    {
        yield return RunSteps(sequence);
        isRunning = false;

        GameManager.Instance.SetState(GameState.FreeRoam);
    }

    IEnumerator RunSteps(Sequence sequence)
    {
        foreach (var step in sequence.steps)
            yield return RunStep(step);


        CGUI.Instace.Hide();
    }
}