using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class DarkMainMenuUI : MonoBehaviour
{
    public MenuController controller;
    public Canvas menuCanvas;
    public Text campaignButton, progressText, nextMission;
    public Image[] segments;
    public GameObject navigation, settingsPanel, exitPanel;
    public void OpenExit()
    {
        Click();
        if (controller != null && controller.ExitDialogue != null) controller.ExitDialogue.SetActive(false);
        if (navigation != null) navigation.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (exitPanel != null) exitPanel.SetActive(true);
    }
    public void CancelExit()
    {
        Click();
        if (exitPanel != null) exitPanel.SetActive(false);
        if (navigation != null) navigation.SetActive(true);
    }
    public void ConfirmExit()
    {
        Click();
        PlayerPrefs.Save();
        Application.Quit();
    }
    public Image[] difficultyButtons;
    public Text difficultyDescription;
    public Sprite difficultyNormal, difficultySelected;
    public void Easy() { SetDifficulty(0); }
    public void Normal() { SetDifficulty(1); }
    public void Expert() { SetDifficulty(2); }
    private void SetDifficulty(int mode) { Click(); DarkDifficultyManager.Select(mode); RefreshDifficulty(); }
    private void RefreshDifficulty()
    {
        int mode = DarkDifficultyManager.Current;
        if (difficultyButtons != null)
            for (int i = 0; i < difficultyButtons.Length; i++)
                if (difficultyButtons[i] != null) difficultyButtons[i].sprite = i == mode ? difficultySelected : difficultyNormal;
        if (difficultyDescription != null) difficultyDescription.text = mode == 0 ? "Forgiving combat and reduced enemy damage" : mode == 1 ? "Balanced tactical combat" : "Faster and more aggressive enemies";
    }
    public Slider volumeSlider;
    public Text volumeText;
    public void OpenSettings()
    {
        Click();
        if (navigation != null) navigation.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(true);
        RefreshDifficulty();
    }
    public void CloseSettings()
    {
        Click();
        PlayerPrefs.Save();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (navigation != null) navigation.SetActive(true);
    }
    private void Click()
    {
        if (controller != null && controller.soundSource != null && controller.clickSound != null)
            controller.soundSource.PlayOneShot(controller.clickSound);
    }
    private void ChangeVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat("volume", AudioListener.volume);
        PlayerPrefs.Save();
        if (volumeText != null) volumeText.text = Mathf.RoundToInt(AudioListener.volume * 100f) + "%";
    }
    private CanvasGroup legacyGroup;
    private float oldAlpha;
    private bool oldInteractable, oldBlocks;
    private bool hidden;
    private static readonly string[] Titles = { "THE MYSTERIOUS MAN", "ENEMY TERRITORY", "FINDING FATHER", "ELIMINATE THE THREAT", "THE CIVILIAN" };

    void Start()
    {
        if (controller == null || menuCanvas == null || controller.levelselection == null)
        { Debug.LogError("DARK: Main menu references missing. Run the main menu builder."); enabled = false; return; }
        if (controller.ExitDialogue != null) controller.ExitDialogue.SetActive(false);
        legacyGroup = controller.levelselection.GetComponent<CanvasGroup>();
        if (legacyGroup == null) legacyGroup = controller.levelselection.AddComponent<CanvasGroup>();
        oldAlpha = legacyGroup.alpha;
        oldInteractable = legacyGroup.interactable;
        oldBlocks = legacyGroup.blocksRaycasts;
        if (volumeSlider != null)
        {
            volumeSlider.value = Mathf.Clamp01(PlayerPrefs.GetFloat("volume", 1f));
            ChangeVolume(volumeSlider.value);
            volumeSlider.onValueChanged.AddListener(ChangeVolume);
        }
        RefreshDifficulty();
        Refresh();
    }
    static bool Visible(GameObject item) { return item != null && item.activeInHierarchy; }
    void LateUpdate() { Refresh(); }
    void Refresh()
    {
        if (legacyGroup == null) return;
        bool show = Visible(controller.levelselection) && !Visible(controller.ExitDialogue) && !Visible(controller.settingpanel) && !Visible(controller.Helppanel) && !Visible(controller.volumepanel);
        menuCanvas.enabled = show;
        if (show && !hidden)
        {
            legacyGroup.alpha = 0; legacyGroup.interactable = false; legacyGroup.blocksRaycasts = false; hidden = true;
        }
        else if (!show && hidden) Restore();
        if (!show) return;
        int n = Mathf.Clamp(DarkCampaignProgress.HighestCompleted, 0, 5);
        campaignButton.text = n == 0 ? "START CAMPAIGN  >>" : n == 5 ? "REPLAY CAMPAIGN  >>" : "CONTINUE CAMPAIGN  >>";
        progressText.text = "CAMPAIGN PROGRESS   " + n + " / 5";
        nextMission.text = n == 5 ? "CAMPAIGN COMPLETE - REPLAY ANY MISSION" : "NEXT MISSION: " + Titles[n];
        for (int i = 0; i < segments.Length; i++) segments[i].color = i < n ? new Color(.30f, .95f, .12f) : new Color(.22f,.24f,.26f);
    }
    void Restore()
    {
        if (legacyGroup != null && hidden) { legacyGroup.alpha = oldAlpha; legacyGroup.interactable = oldInteractable; legacyGroup.blocksRaycasts = oldBlocks; }
        hidden = false;
    }
    void OnDestroy() { if (volumeSlider != null) volumeSlider.onValueChanged.RemoveListener(ChangeVolume); }
    void OnDisable() { Restore(); if (menuCanvas != null) menuCanvas.enabled = false; }
}
