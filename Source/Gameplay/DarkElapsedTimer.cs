using UnityEngine;
using UnityEngine.UI;

[DefaultExecutionOrder(1100)]
public class DarkElapsedTimer : MonoBehaviour
{
    private Level1Controller mission;
    private Text timerText;
    private float elapsedTime = 0f;
    private bool initialized = false;

    private void Start()
    {
        InitializeTimer();
    }

    private void InitializeTimer()
    {
        mission = FindObjectOfType<Level1Controller>();

        if (mission == null || mission.Timer == null)
            return;

        timerText =
            mission.Timer.GetComponentInChildren<Text>(true);

        if (timerText == null)
            return;

        TimeCounter oldCounter =
            mission.Timer.GetComponent<TimeCounter>();

        if (oldCounter != null)
        {
            oldCounter.LevelFailedOnCounter = false;
            oldCounter.enabled = false;
        }

        Text[] labels =
            mission.Timer.GetComponentsInChildren<Text>(true);

        foreach (Text label in labels)
        {
            if (label.gameObject.name == "Time Left Label")
            {
                label.text = "TIME";
            }
        }

        elapsedTime = 0f;
        timerText.text = "00:00";
        timerText.color = Color.white;

        initialized = true;
    }

    private void LateUpdate()
    {
        if (!initialized)
        {
            InitializeTimer();
            return;
        }

        if (mission == null || timerText == null)
            return;

        bool missionComplete =
            mission.LevelcompleteDialog != null &&
            mission.LevelcompleteDialog.activeInHierarchy;

        bool missionFailed =
            mission.LevelFailDialog != null &&
            mission.LevelFailDialog.activeInHierarchy;

        bool paused =
            mission.PauseDialog != null &&
            mission.PauseDialog.activeInHierarchy;

        if (!missionComplete &&
            !missionFailed &&
            !paused &&
            Time.timeScale > 0f)
        {
            elapsedTime += Time.deltaTime;
        }

        int totalSeconds =
            Mathf.FloorToInt(elapsedTime);

        int minutes = totalSeconds / 60;
        int seconds = totalSeconds % 60;

        timerText.text =
            minutes.ToString("00") + ":" +
            seconds.ToString("00");

        timerText.color = Color.white;
    }
}