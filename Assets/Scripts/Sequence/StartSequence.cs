using UnityEngine;

public class StartSequence : MonoBehaviour
{
    public Sequence sequence;

    [SerializeField] bool runOnce = true;
    [SerializeField] bool autoRun;

    public bool canRun = true;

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

        SequenceRunner.Instance.Play(sequence);

        if (runOnce)
            if (SequenceRunner.Instance.isRunning)
                canRun = false;
    }
}
