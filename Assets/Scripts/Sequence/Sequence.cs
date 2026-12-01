using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Sequence", menuName = "Sequence")]
public class Sequence : ScriptableObject
{
    public List<SequenceStep> steps;
}
