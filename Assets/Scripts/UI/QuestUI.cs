using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestUI : MonoBehaviour
{
    [SerializeField] TMP_Text questText;
    [SerializeField] TMP_Text questSubtext;

    [SerializeField] GameObject questTrackingMenu;
    [SerializeField] GameObject questlistParent;
    [SerializeField] GameObject questlistPrefab;

    List<GameObject> questEntries = new();

    bool menuOpen;

    private void Awake()
    {
        QuestManager.OnQuestTracked += UpdateText;
        QuestManager.OnQuestTracked += Rebuild;
        QuestManager.OnQuestAdded += Rebuild;
        QuestManager.OnQuestCompleted += Rebuild;

        UpdateText(null);
        questTrackingMenu.SetActive(false);
    }

    private void OnDestroy()
    {
        QuestManager.OnQuestTracked -= UpdateText;
        QuestManager.OnQuestTracked -= Rebuild;
        QuestManager.OnQuestAdded -= Rebuild;
        QuestManager.OnQuestCompleted -= Rebuild;
    }

    private void Update()
    {
        if (InputManager.Instance.questMenuKey.WasPressedThisFrame() && (GameManager.Instance.gameState == GameState.FreeRoam || menuOpen))
            ToggleMenu();
    }

    void Rebuild(Quest aQuest)
    {
        if (menuOpen)
            BuildQuestList();
    }

    void ClearUI()
    {
        foreach (var slot in questEntries)
            Destroy(slot);

        questEntries.Clear();
    }

    void BuildQuestList()
    {
        ClearUI();

        foreach (var quest in QuestManager.Instance.activeQuests)
        {
            GameObject newQuest = Instantiate(questlistPrefab, questlistParent.transform);

            newQuest.GetComponent<QuestEntry>().SetQuest(quest);
            newQuest.GetComponent<QuestEntry>().UpdateUI(QuestManager.Instance.trackedQuest == quest);

            newQuest.GetComponent<Button>().onClick.AddListener(() => QuestManager.Instance.TrackQuest(quest));

            questEntries.Add(newQuest);
        }
    }

    void ToggleMenu()
    {
        menuOpen = !menuOpen;
        questTrackingMenu.SetActive(menuOpen);

        if (menuOpen)
        {
            GameManager.Instance.SetState(GameState.Menu);
            BuildQuestList();
        }
        else
        {
            GameManager.Instance.SetState(GameState.FreeRoam);
            ClearUI();
        }
    }

    void UpdateText(Quest aQuest)
    {
        if (aQuest != null)
        {

            if (questText != null)
                questText.text = aQuest.displayName;

            if (questSubtext != null)
                questSubtext.text = aQuest.description;
        }
        else
        {
            if (questText != null)
                questText.text = "";

            if (questSubtext != null)
                questSubtext.text = "";
        }
    }
}
