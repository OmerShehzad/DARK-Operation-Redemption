using UnityEngine;

// Shared campaign settings. No component or scene attachment is needed.
public static class DarkDifficultyManager
{
    private const string Key = "Dark_Campaign_Difficulty";
    public static int Current { get { return Mathf.Clamp(PlayerPrefs.GetInt(Key, 1), 0, 2); } }
    public static void Select(int mode) { PlayerPrefs.SetInt(Key, Mathf.Clamp(mode, 0, 2)); PlayerPrefs.Save(); }
    public static float Detection { get { return Current == 0 ? 40f : Current == 1 ? 50f : 60f; } }
    public static float Range { get { return Current == 0 ? 30f : Current == 1 ? 40f : 50f; } }
    public static float Think { get { return Current == 0 ? .25f : Current == 1 ? .15f : .08f; } }
    public static float Preparation { get { return Current == 0 ? .40f : Current == 1 ? .25f : .15f; } }
    public static int Burst { get { return Current == 0 ? 2 : 3; } }
    public static float Recovery { get { return Current == 0 ? Random.Range(2f, 3f) : Current == 1 ? Random.Range(1.5f, 2f) : Random.Range(.8f, 1.2f); } }
    public static float Spread { get { return Current == 0 ? 1.5f : Current == 1 ? 1.15f : 1f; } }
    public static float Damage { get { return Current == 0 ? Random.Range(3, 6) : Current == 1 ? Random.Range(5, 9) : Random.Range(8, 13); } }
}
