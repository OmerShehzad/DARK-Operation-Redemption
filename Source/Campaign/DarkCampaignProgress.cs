using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(1500)]
public class DarkCampaignProgress : MonoBehaviour
{
    private const string ProgressKey =
        "Dark_Campaign_HighestCompleted";

    private Level1Controller mission;
    private bool completionRecorded;

    public static int HighestCompleted
    {
        get
        {
            return Mathf.Clamp(
                PlayerPrefs.GetInt(ProgressKey, 0),
                0,
                5
            );
        }
    }

    public static int HighestUnlocked
    {
        get
        {
            return Mathf.Clamp(
                HighestCompleted + 1,
                1,
                5
            );
        }
    }

    public static bool IsUnlocked(int level)
    {
        return level >= 1 &&
               level <= HighestUnlocked;
    }

    public static bool IsCompleted(int level)
    {
        return level >= 1 &&
               level <= HighestCompleted;
    }

    public static void CompleteMission(int level)
    {
        if (level < 1 || level > 5)
            return;

        int previous = HighestCompleted;

        if (level > previous + 1)
        {
            Debug.LogWarning(
                "DARK: Previous missions must be completed first."
            );

            return;
        }

        int completed = Mathf.Max(previous, level);

        PlayerPrefs.SetInt(
            ProgressKey,
            completed
        );

        PlayerPrefs.SetInt(
            "Unlock_Level",
            Mathf.Clamp(completed + 1, 1, 5)
        );

        PlayerPrefs.Save();

        Debug.Log(
            "DARK: Campaign progress saved. " +
            "Completed: " + HighestCompleted +
            " | Unlocked: " + HighestUnlocked
        );
    }

    private void Awake()
    {
        mission = FindObjectOfType<Level1Controller>();
    }

    private void Update()
    {
        CheckCompletion();
    }

    private void LateUpdate()
    {
        CheckCompletion();
    }

    private void CheckCompletion()
    {
        if (completionRecorded)
            return;

        if (mission == null)
        {
            mission =
                FindObjectOfType<Level1Controller>();

            if (mission == null)
                return;
        }

        if (mission.LevelcompleteDialog == null)
            return;

        if (mission.LevelcompleteDialog.activeInHierarchy)
        {
            CompleteMission(mission.LevelNumber);
            completionRecorded = true;
        }
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused)
        {
            CheckCompletion();
            PlayerPrefs.Save();
        }
    }

    private void OnApplicationQuit()
    {
        CheckCompletion();
        PlayerPrefs.Save();
    }

    private void OnDisable()
    {
        CheckCompletion();
    }
}