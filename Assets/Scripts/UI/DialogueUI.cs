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
        DialogueManager.displayChoices += DisplayChoices;
        DialogueManager.ChoiceMade += RemoveChoices;
    }

    private void OnDestroy()
    {
        DialogueManager.NewLine -= UpdateDialogue;
        DialogueManager.DialogueStart -= ShowDialogue;
        DialogueManager.DialogueEnd -= HideDialogue;
        DialogueManager.displayChoices -= DisplayChoices;
        DialogueManager.ChoiceMade -= RemoveChoices;
    }

    void ShowDialogue()
    {
        dialoguePanel.SetActive(true);
    }

    void HideDialogue()
    {
        dialoguePanel.SetActive(false);
    }

    void UpdateDialogue(Speaker speaker, string line)
    {
        CharacterData data = CharacterDataBase.Get(speaker);

        if (data != null)
        {
            nameText.color = data.nameColor;
            dialogueText.color = data.spokenColor;
        }
        else
        {
            nameText.color = Color.white;
            dialogueText.color = Color.white;
        }

        dialogueText.text = line;

        if (speaker != Speaker.None)
            nameText.text = speaker.ToString();
        else
            nameText.text = "";
    }

    void RemoveChoices()
    {
        foreach (var obj in choiceList)
        {
            Destroy(obj);
        }

        choiceList.Clear();
    }

    void DisplayChoices(List<SequenceStep.ChoiceOption> choices)
    {
        RemoveChoices();

        for (int i = 0; i < choices.Count; i++)
        {
            GameObject obj = Instantiate(choicePrefab, choiceParent.transform);
            obj.GetComponent<DialogueOption>().SetText(choices[i].text, i);
            choiceList.Add(obj);
        }
    }
}
