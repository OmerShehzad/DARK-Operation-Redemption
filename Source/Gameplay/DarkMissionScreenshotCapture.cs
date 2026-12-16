using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class DarkMissionScreenshotCapture : MonoBehaviour
{
    private bool capturing = false;

    private void Update()
    {
#if UNITY_EDITOR
        if (Input.GetKeyDown(KeyCode.F8) && !capturing)
        {
            StartCoroutine(CaptureMission());
        }
#endif
    }

    private IEnumerator CaptureMission()
    {
        Level1Controller mission =
            FindObjectOfType<Level1Controller>();

        if (mission == null)
        {
            Debug.LogWarning("Mission controller not found.");
            yield break;
        }

        int level = mission.LevelNumber;

        if (level < 1 || level > 5)
        {
            Debug.LogWarning("Invalid mission number.");
            yield break;
        }

        capturing = true;

        string folder = Path.Combine(
            Application.dataPath,
            "DarkMissionUI/Thumbnails"
        );

        Directory.CreateDirectory(folder);

        string filename = "Mission" +
            level.ToString("00") + ".png";

        string path = Path.Combine(folder, filename);

        Canvas[] canvases =
            FindObjectsOfType<Canvas>();

        List<Canvas> hiddenCanvases =
            new List<Canvas>();

        foreach (Canvas canvas in canvases)
        {
            if (canvas.enabled)
            {
                hiddenCanvases.Add(canvas);
                canvas.enabled = false;
            }
        }

        yield return new WaitForEndOfFrame();

        Texture2D screenshot = null;

        try
        {
            screenshot = new Texture2D(
                Screen.width,
                Screen.height,
                TextureFormat.RGB24,
                false
            );

            screenshot.ReadPixels(
                new Rect(
                    0,
                    0,
                    Screen.width,
                    Screen.height
                ),
                0,
                0
            );

            screenshot.Apply();

            File.WriteAllBytes(
                path,
                screenshot.EncodeToPNG()
            );

            Debug.Log(
                "DARK: Screenshot saved to " + path
            );
        }
        finally
        {
            foreach (Canvas canvas in hiddenCanvases)
            {
                if (canvas != null)
                    canvas.enabled = true;
            }

            if (screenshot != null)
                Destroy(screenshot);

            capturing = false;
        }
    }
}