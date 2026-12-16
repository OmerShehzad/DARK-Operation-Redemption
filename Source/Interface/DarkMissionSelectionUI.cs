using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[DefaultExecutionOrder(100)]
public class DarkMissionSelectionUI : MonoBehaviour
{
    public LevelSelectionController controller;
    public RectTransform root;
    public RectTransform layout;
    public Image[] cardFrames = new Image[5];
    public Image[] statusFrames = new Image[5];
    public Image[] thumbnails = new Image[5];
    public Image[] badges = new Image[5];
    public Image[] progressSegments = new Image[5];
    public Text[] statusLabels = new Text[5];
    public Text[] numberLabels = new Text[5];
    public Button[] cardButtons = new Button[5];
    public Sprite normalFrame, selectedFrame, completedFrame, lockedFrame;
    public Sprite lockIcon, completedIcon;
    public Text detailTitle, detailDescription, detailObjective, progressText, startLabel;
    public Button startButton;
    private int lastSelected = -1, lastCompleted = -1;
    private Vector2 lastSize = Vector2.zero;
    private float lastTap = -10f;
    private int lastTappedMission = -1;
    private static readonly Color Gold = new Color(1f, .67f, .12f);
    private static readonly Color Green = new Color(.37f, 1f, .25f);
    private static readonly Color Grey = new Color(.68f, .70f, .73f);
    private static readonly string[] Titles = { "THE MYSTERIOUS MAN", "ENEMY TERRITORY", "FINDING FATHER", "ELIMINATE THE THREAT", "THE CIVILIAN" };
    private static readonly string[] Descriptions = { "Explore the jungle and locate the mysterious man.", "Enter enemy territory and establish contact with your ally.", "Fight through the enemy position and find your father.", "Secure the open terrain and eliminate the threat.", "Clear the village and reach the civilian." };
    private static readonly string[] Objectives = { "FIND THE MYSTERIOUS MAN\nFOLLOW THE MISSION INSTRUCTIONS", "ELIMINATE 6 ENEMIES\nMEET YOUR CONTACT", "ELIMINATE 4 ENEMIES\nMEET YOUR FATHER", "ELIMINATE 4 ENEMIES", "ELIMINATE 4 ENEMIES\nMEET THE CIVILIAN" };

    private void Start()
    {
        if (controller == null) controller = FindObjectOfType<LevelSelectionController>();
        if (controller == null || root == null || layout == null) { Debug.LogError("DARK: Run the final mission selection builder to connect the UI."); enabled = false; return; }
        FitLayout();
        Refresh();
    }
    private void Update()
    {
        if (root.rect.size != lastSize) FitLayout();
        if (controller.SelectedMission != lastSelected || DarkCampaignProgress.HighestCompleted != lastCompleted) Refresh();
    }
    private void FitLayout()
    {
        lastSize = root.rect.size;
        float scale = Mathf.Min(lastSize.x / 1920f, lastSize.y / 1080f);
        if (scale > 0f) layout.localScale = new Vector3(scale, scale, 1f);
    }
    public void OnMissionTap(int level)
    {
        if (controller == null || !DarkCampaignProgress.IsUnlocked(level)) return;
        float now = Time.unscaledTime;
        bool doubleTap = lastTappedMission == level && now - lastTap <= .35f;
        controller.SelectMission(level);
        lastTappedMission = level;
        lastTap = now;
        Refresh();
        if (doubleTap) { lastTappedMission = -1; controller.StartSelectedMission(); }
    }
    private void Refresh()
    {
        int selected = Mathf.Clamp(controller.SelectedMission, 1, 5);
        int completed = DarkCampaignProgress.HighestCompleted;
        lastSelected = controller.SelectedMission;
        lastCompleted = completed;
        for (int i = 0; i < 5; i++)
        {
            int level = i + 1;
            bool unlocked = DarkCampaignProgress.IsUnlocked(level);
            bool done = DarkCampaignProgress.IsCompleted(level);
            bool chosen = unlocked && level == selected;
            Sprite state = !unlocked ? lockedFrame : done ? completedFrame : normalFrame;
            cardFrames[i].sprite = chosen ? selectedFrame : state;
            statusFrames[i].sprite = state;
            cardButtons[i].interactable = unlocked;
            thumbnails[i].color = unlocked ? Color.white : new Color(.57f, .57f, .57f, 1f);
            badges[i].sprite = done ? completedIcon : lockIcon;
            badges[i].gameObject.SetActive(done || !unlocked);
            statusLabels[i].text = done ? "COMPLETED" : unlocked ? "PLAY" : "LOCKED";
            statusLabels[i].color = done ? Green : unlocked ? Gold : Grey;
            numberLabels[i].color = chosen ? Gold : Color.white;
            progressSegments[i].color = i < completed ? Green : new Color(.24f,.25f,.27f);
        }
        progressText.text = "CAMPAIGN PROGRESS   " + completed + " / 5";
        detailTitle.text = "MISSION " + selected.ToString("00") + " - " + Titles[selected - 1];
        detailDescription.text = Descriptions[selected - 1];
        detailObjective.text = Objectives[selected - 1];
        startButton.interactable = DarkCampaignProgress.IsUnlocked(selected);
        startLabel.text = DarkCampaignProgress.IsCompleted(selected) ? "REPLAY MISSION  >>" : "START MISSION  >>";
    }
}
