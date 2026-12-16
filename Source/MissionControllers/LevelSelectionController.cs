using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectionController : MonoBehaviour
{
    public AudioSource soundsource;
    public AudioClip clickSound, hoverSound;

    public int SelectedMission { get; private set; }

    private void Start()
    {
        Time.timeScale = 1f;

        SelectedMission =
            DarkCampaignProgress.HighestUnlocked;
    }

    public void onclicksounds()
    {
        if (soundsource != null && clickSound != null)
        {
            soundsource.PlayOneShot(clickSound);
        }
    }

    public void SelectMission(int level)
    {
        if (!DarkCampaignProgress.IsUnlocked(level))
            return;

        SelectedMission = level;

        onclicksounds();
    }

    public void StartSelectedMission()
    {
        LoadMission(SelectedMission);
    }

    public void LoadMission(int level)
    {
        if (level < 1 || level > 5)
            return;

        if (!DarkCampaignProgress.IsUnlocked(level))
        {
            Debug.Log("DARK: Mission is locked.");
            return;
        }

        onclicksounds();

        Time.timeScale = 1f;

        PlayerPrefs.SetInt("LevelNumber", level);
        PlayerPrefs.Save();

        SceneManager.LoadScene(2);
    }

    public void L1()
    {
        LoadMission(1);
    }

    public void L2()
    {
        LoadMission(2);
    }

    public void L3()
    {
        LoadMission(3);
    }

    public void L4()
    {
        LoadMission(4);
    }

    public void L5()
    {
        LoadMission(5);
    }

    public void L6() { }
    public void L7() { }
    public void L8() { }
    public void L9() { }
    public void L10() { }

    public void Back()
    {
        onclicksounds();

        Time.timeScale = 1f;

        SceneManager.LoadScene(0);
    }
}