using UnityEngine;

public class StartSequence : MonoBehaviour
{
    public Sequence sequence;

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

        canRun = false;
        SequenceRunner.Instance.Play(sequence);
    }
}
