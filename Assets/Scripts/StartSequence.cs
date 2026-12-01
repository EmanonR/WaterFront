using UnityEngine;

public class StartSequence : MonoBehaviour
{
    public Sequence sequence;

    public bool autoRun { get; private set; }

    public bool canRun;

    private void Update()
    {
        if (autoRun)
            RunSequence();
    }

    public void RunSequence()
    {
        if (sequence == null)
            return;

        if (!canRun)
            return;

        canRun = false;
        SequenceRunner.Instance.Play(sequence);
    }
}
