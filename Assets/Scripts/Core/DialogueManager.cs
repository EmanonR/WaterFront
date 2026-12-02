using System;
using System.Collections.Generic;

public static class DialogueManager
{
    public static bool inDialogue { get; private set; }
    static int currentLine;
    static List<DialogueLine> lines = new();

    public static event Action DialogueStart;
    public static event Action DialogueEnd;
    public static event Action<string, string> NewLine;
    public static event Action<List<SequenceStep.ChoiceOption>> displayChoices;
    public static int chosenIndex = -1;
    public static event Action ChoiceMade;

    public static void Choose(int index)
    {
        chosenIndex = index;
        ChoiceMade?.Invoke();
    }

    public static void DisplayChoices(List<SequenceStep.ChoiceOption> choices)
    {
        if (choices == null || choices.Count == 0)
            return;

        chosenIndex = -1;
        displayChoices?.Invoke(choices);
    }

    public static void StartDialogue(List<SequenceStep.Dialogue> blocks)
    {
        if (blocks == null || blocks.Count == 0)
            return;

        inDialogue = true;
        currentLine = 0;
        lines.Clear();

        foreach (SequenceStep.Dialogue block in blocks)
        {
            foreach (string line in block.lines)
            {
                lines.Add(new DialogueLine(block.speakerName, line));
            }
        }

        if (lines.Count == 0)
        {
            EndDialogue();
            return;
        }

        DialogueStart?.Invoke();
        NewLine?.Invoke(lines[currentLine].speakerName, lines[currentLine].speakerLine);
    }

    public static void AdvanceDialogue()
    {
        if (lines.Count == 0 || lines == null)
            return;

        //Next line in dialogue
        currentLine++;

        //End dialogue
        if (currentLine >= lines.Count)
        {
            EndDialogue();
            return;
        }


        NewLine?.Invoke(lines[currentLine].speakerName, lines[currentLine].speakerLine);
    }

    public static void EndDialogue()
    {
        inDialogue = false;
        currentLine = 0;
        lines.Clear();
        DialogueEnd?.Invoke();
    }

    public class DialogueLine
    {
        public string speakerName;
        public string speakerLine;

        public DialogueLine(string name, string line)
        {
            speakerName = name;
            speakerLine = line;
        }
    }
}
