using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance { get; private set; }

    [System.Serializable]
    public class QuestTask
    {
        public string questTitle;
        [TextArea] public string objectiveDescription;
    }

    [Header("UI References")]
    [SerializeField] private GameObject questPanel;
    [SerializeField] private TextMeshProUGUI questTitleText;
    [SerializeField] private TextMeshProUGUI objectiveText;

    [Header("Quest Sequence")]
    [SerializeField]
    private List<QuestTask> questTasks = new List<QuestTask>()
    {
        new QuestTask { questTitle = "The Sealed Altar", objectiveDescription = "Place the relic on the pedestal." },
        new QuestTask { questTitle = "Awakened Guardian", objectiveDescription = "Defeat the boss." },
        new QuestTask { questTitle = "Path Opened", objectiveDescription = "Proceed through the unlocked gate." }
    };

    private int currentTaskIndex = 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        if (questTasks.Count > 0)
            ShowTask(0);
    }

    public void AdvanceQuest()
    {
        currentTaskIndex++;
        if (currentTaskIndex < questTasks.Count)
        {
            ShowTask(currentTaskIndex);
        }
        else
        {
            // All tasks finished
            if (questTitleText != null) questTitleText.text = "Quest Complete";
            if (objectiveText != null) objectiveText.text = "All objectives cleared.";
        }
    }

    public void ShowTask(int index)
    {
        if (index < 0 || index >= questTasks.Count) return;

        currentTaskIndex = index;
        if (questPanel != null) questPanel.SetActive(true);
        if (questTitleText != null) questTitleText.text = questTasks[index].questTitle;
        if (objectiveText != null) objectiveText.text = questTasks[index].objectiveDescription;
    }

    public void SetQuestPanelVisible(bool visible)
    {
        if (questPanel != null)
            questPanel.SetActive(visible);
    }
}
