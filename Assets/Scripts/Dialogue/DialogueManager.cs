using System;
using System.Collections.Generic;
using UnityEngine;

public static class DialogueManager
{
    static int currentLine;

    static List<DialogueLine> lines = new();

    public static event Action DialogueStart;
    public static event Action DialogueEnd;
    public static event Action<string, string> NewLine;

    public static void StartDialogue(Conversation conversation)
    {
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
