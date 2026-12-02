using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueOption : MonoBehaviour
{
    public TMP_Text choiceText;
    public Button button;

    int index;

    public void SetText(string text, int i)
    {
        choiceText.text = text;
        index = i;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => DialogueManager.Choose(index));
    }
}
