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

    public static void StartDialogue(Conversation conversation)
    {
        if (conversation == null)
            return;

        if (conversation.Dialogues.Count == 0)
            return;

        inDialogue = true;
        currentLine = 0;
        lines.Clear();

        foreach (Dialogue dialogue in conversation.Dialogues)
        {
            string name = "";

            name = dialogue.speakerName;

            foreach (var line in dialogue.lines)
            {
                lines.Add(new DialogueLine(name, line));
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
