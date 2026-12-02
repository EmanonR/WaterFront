using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("Main")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;
    public TMP_Text nameText;

    [Header("Choises")]
    public GameObject choicePrefab;
    public GameObject choiceParent;

    List<GameObject> choiceList = new();

    private void Awake()
    {
        dialoguePanel.SetActive(false);

        DialogueManager.NewLine += UpdateDialogue;
        DialogueManager.DialogueStart += ShowDialogue;
        DialogueManager.DialogueEnd += HideDialogue;
    }

    private void OnDestroy()
    {
        DialogueManager.NewLine -= UpdateDialogue;
        DialogueManager.DialogueStart -= ShowDialogue;
        DialogueManager.DialogueEnd -= HideDialogue;
    }

    void ShowDialogue()
    {
        dialoguePanel.SetActive(true);
    }

    void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    void UpdateDialogue(string name, string line)
    {
        dialogueText.text = line;
        nameText.text = name;
    }

    //replace string (most likely)
    void DisplayChoices(List<SequenceStep.ChoiceOption> choices)
    {
        foreach (var obj in choiceList)
        {
            Destroy(obj);
        }

        choiceList.Clear();

        foreach (var choice in choices)
        {
            GameObject obj = Instantiate(choicePrefab, choiceParent.transform);
            obj.GetComponent<DialogueOption>().SetText(choice.text);
            choiceList.Add(obj);
        }
    }
}
