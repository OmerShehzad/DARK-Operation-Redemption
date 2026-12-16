using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[DefaultExecutionOrder(1000)]
public class DarkHUDFinalRefinement : MonoBehaviour
{
    private Level1Controller mission;
    private PlayerWeapons weapons;

    private Transform hud;
    private Transform controlPanel;

    private Text missionTitle;
    private Text objectiveText;
    private Text timerText;

    private GameObject pauseOverlay;

    private bool ammoInitialized;
    private bool healthStyled;
    private bool initialized;

    private Color orange = new Color(1f, 0.48f, 0f, 1f);
    private Color dark = new Color(0.025f, 0.025f, 0.035f, 0.94f);

    private Font uiFont;

    public int pistolMagazines = 4;
    public int rifleMagazines = 4;
    public int shotgunMagazines = 3;
    public int sniperMagazines = 3;
    public int bowArrows = 20;

    private void Start()
    {
        uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");
        InitializeHUD();
    }

    private void LateUpdate()
    {
        if (!initialized)
        {
            InitializeHUD();
            return;
        }

        if (weapons == null)
        {
            weapons = FindObjectOfType<PlayerWeapons>();
            ammoInitialized = false;
        }

        HideUnusedControls();
        UpdateMissionObjective();
        UpdateTimerColor();
        LimitAmmunition();
        ImproveHealthPanel();
        UpdatePauseMenu();
    }

    // =========================================
    // INITIALIZE
    // =========================================

    private void InitializeHUD()
    {
        mission = FindObjectOfType<Level1Controller>();
        weapons = FindObjectOfType<PlayerWeapons>();

        GameObject canvas = GameObject.Find("Canvas");

        if (canvas == null || mission == null)
            return;

        hud = canvas.transform.Find("Dark Modern HUD");

        if (hud == null)
            return;

        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig != null)
        {
            controlPanel = rig.transform.Find(
                "CF2-Canvas/CF2-Panel"
            );
        }

        HideUnusedControls();
        CreateMissionBanner();
        ImproveTimer();
        ImproveWeaponDisplay();
        CreatePauseMenu(canvas.transform);

        initialized = true;

        Debug.Log("DARK: Final HUD refinement initialized.");
    }

    // =========================================
    // REMOVE UNUSED CONTROLS
    // =========================================

    private void HideUnusedControls()
    {
        if (controlPanel == null)
            return;

        HideObject(controlPanel.Find("Button-Use"));
        HideObject(controlPanel.Find("Button-Grenade"));
        HideObject(controlPanel.Find("Button-Throw"));
        HideObject(controlPanel.Find("Back"));
    }

    private void HideObject(Transform item)
    {
        if (item != null && item.gameObject.activeSelf)
            item.gameObject.SetActive(false);
    }

    // =========================================
    // DYNAMIC MISSION BANNER
    // =========================================

    private void CreateMissionBanner()
    {
        Transform oldBanner = hud.Find("Mission Banner");

        if (oldBanner != null)
            oldBanner.gameObject.SetActive(false);

        RectTransform banner = CreatePanel(
            hud,
            "Dynamic Mission Banner",
            new Vector2(0.5f, 1f),
            new Vector2(0f, -35f),
            new Vector2(325f, 58f),
            dark
        );

        AddBorder(banner.gameObject, orange);

        missionTitle = CreateText(
            banner,
            "Mission Number",
            "MISSION 01",
            new Vector2(0f, 16f),
            new Vector2(300f, 22f),
            17,
            Color.white
        );

        objectiveText = CreateText(
            banner,
            "Objective",
            "FOLLOW THE RADAR MARKER",
            new Vector2(0f, -12f),
            new Vector2(310f, 28f),
            15,
            orange
        );
    }

    private void UpdateMissionObjective()
    {
        if (mission == null || objectiveText == null)
            return;

        int level = mission.LevelNumber;
        int kills = mission.CountDeath;

        missionTitle.text =
            "MISSION " + level.ToString("00");

        string objective = "";

        if (IsActive(mission.LevelcompleteDialog))
        {
            objectiveText.text = "MISSION COMPLETE";
            objectiveText.color = Color.green;
            return;
        }

        if (IsActive(mission.LevelFailDialog))
        {
            objectiveText.text = "MISSION FAILED";
            objectiveText.color = Color.red;
            return;
        }

        objectiveText.color = orange;

        switch (level)
        {
            case 1:

                if (IsActive(mission.Pickup))
                {
                    objective = "COLLECT THE MARKED PICKUP";
                }
                else if (IsActive(mission.Trigger2))
                {
                    objective = "FOLLOW THE NEXT RADAR MARKER";
                }
                else
                {
                    objective = "FIND THE MYSTERIOUS MAN";
                }

                break;

            case 2:

                if (kills >= 6 || IsActive(mission.TriggerL2))
                {
                    objective =
                        "MEET YOUR CONTACT\nFollow the radar marker";
                }
                else
                {
                    objective =
                        "ELIMINATE ALL ENEMIES  " +
                        Mathf.Clamp(kills, 0, 6) + " / 6";
                }

                break;

            case 3:

                if (kills >= 4)
                {
                    objective =
                        "MEET YOUR FATHER\nFollow the radar marker";
                }
                else
                {
                    objective =
                        "ELIMINATE ALL ENEMIES  " +
                        Mathf.Clamp(kills, 0, 4) + " / 4";
                }

                break;

            case 4:

                objective =
                    "ELIMINATE ALL ENEMIES  " +
                    Mathf.Clamp(kills, 0, 4) + " / 4";

                break;

            case 5:

                if (kills >= 4 || IsActive(mission.trigger5))
                {
                    objective =
                        "MEET THE CIVILIAN\nFollow the radar marker";
                }
                else
                {
                    objective =
                        "ELIMINATE ALL ENEMIES  " +
                        Mathf.Clamp(kills, 0, 4) + " / 4";
                }

                break;

            default:

                objective = "FOLLOW THE RADAR MARKER";

                break;
        }

        objectiveText.text = objective;
    }

    private bool IsActive(GameObject item)
    {
        return item != null && item.activeInHierarchy;
    }

    // =========================================
    // TIMER DESIGN
    // =========================================

    private void ImproveTimer()
    {
        if (mission.Timer == null)
            return;

        GameObject timer = mission.Timer;

        Image background = timer.GetComponent<Image>();

        if (background != null)
            background.color = dark;

        RectTransform rect = timer.GetComponent<RectTransform>();

        if (rect != null)
        {
            SetRect(
                rect,
                new Vector2(0.5f, 1f),
                new Vector2(0f, -83f),
                new Vector2(155f, 31f)
            );
        }

        AddBorder(timer, orange);

        timerText = timer.GetComponentInChildren<Text>(true);

        if (timerText != null)
        {
            timerText.fontStyle = FontStyle.Bold;
            timerText.color = Color.white;
            timerText.alignment = TextAnchor.MiddleRight;

            SetRect(
                timerText.rectTransform,
                new Vector2(0.5f, 0.5f),
                new Vector2(34f, 0f),
                new Vector2(72f, 28f)
            );
        }

        CreateClockIcon(
            timer.transform,
            new Vector2(-59f, 0f)
        );

        CreateText(
            timer.transform,
            "Time Left Label",
            "TIME LEFT",
            new Vector2(-18f, 0f),
            new Vector2(62f, 25f),
            10,
            Color.white
        );
    }

    private void CreateClockIcon(
        Transform parent,
        Vector2 position)
    {
        GameObject icon = new GameObject(
            "Stopwatch Icon",
            typeof(RectTransform),
            typeof(Image)
        );

        icon.transform.SetParent(parent, false);

        SetRect(
            icon.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            position,
            new Vector2(22f, 22f)
        );

        Texture2D texture = new Texture2D(
            64, 64, TextureFormat.RGBA32, false
        );

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    new Vector2(32, 29)
                );

                bool ring = distance >= 20f &&
                            distance <= 24f;

                bool hand1 = x >= 30 && x <= 34 &&
                             y >= 29 && y <= 45;

                bool hand2 = x >= 32 && x <= 44 &&
                             y >= 27 && y <= 31;

                bool top = x >= 26 && x <= 38 &&
                           y >= 55 && y <= 61;

                texture.SetPixel(
                    x, y,
                    ring || hand1 || hand2 || top
                    ? Color.white
                    : Color.clear
                );
            }
        }

        texture.Apply();

        Image image = icon.GetComponent<Image>();

        image.sprite = Sprite.Create(
            texture,
            new Rect(0, 0, 64, 64),
            new Vector2(0.5f, 0.5f)
        );

        image.raycastTarget = false;
    }

    private void UpdateTimerColor()
    {
        if (timerText == null)
            return;

        string[] parts = timerText.text.Trim().Split(':');

        if (parts.Length != 2)
            return;

        int minutes;
        int seconds;

        if (!int.TryParse(parts[0], out minutes))
            return;

        if (!int.TryParse(parts[1], out seconds))
            return;

        int remaining = minutes * 60 + seconds;

        if (remaining <= 15)
            timerText.color = Color.red;
        else if (remaining <= 60)
            timerText.color = orange;
        else
            timerText.color = Color.white;
    }

    // =========================================
    // HEALTH PANEL
    // =========================================

    private void ImproveHealthPanel()
    {
        if (healthStyled)
            return;

        Transform health = hud.Find("Modern Health Bar");

        if (health == null)
            return;

        AddBorder(health.gameObject, orange);

        RectTransform cross = CreatePanel(
            health,
            "Medical Icon",
            new Vector2(0.5f, 0.5f),
            new Vector2(-75f, 10f),
            new Vector2(14f, 14f),
            new Color(0.7f, 0.03f, 0.03f, 1f)
        );

        CreatePanel(
            cross,
            "Vertical Cross",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(4f, 11f),
            Color.white
        );

        CreatePanel(
            cross,
            "Horizontal Cross",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(11f, 4f),
            Color.white
        );

        Text[] labels = health.GetComponentsInChildren<Text>(true);

        foreach (Text label in labels)
        {
            if (label.text == "HEALTH")
            {
                label.rectTransform.anchoredPosition +=
                    new Vector2(12f, 0f);
            }
        }

        healthStyled = true;
    }

    // =========================================
    // WEAPON DISPLAY AND ARROWS
    // =========================================

    private void ImproveWeaponDisplay()
    {
        Transform display =
            hud.Find("Selected Weapon Display");

        if (display != null)
        {
            AddBorder(display.gameObject, orange);

            CreateButton(
                display,
                "Previous Weapon",
                "<",
                new Vector2(-70f, 0f),
                new Vector2(17f, 36f),
                dark,
                delegate { SwitchWeapon(-1); }
            );

            CreateButton(
                display,
                "Next Weapon",
                ">",
                new Vector2(70f, 0f),
                new Vector2(17f, 36f),
                dark,
                delegate { SwitchWeapon(1); }
            );

            Transform icon = display.Find(
                "Selected Weapon Icon"
            );

            if (icon != null)
            {
                SetRect(
                    icon.GetComponent<RectTransform>(),
                    new Vector2(0.5f, 0.5f),
                    new Vector2(-43f, 0f),
                    new Vector2(42f, 32f)
                );
            }
        }

        Transform backpack = hud.Find("Inventory Toggle");

        if (backpack != null)
        {
            SetRect(
                backpack.GetComponent<RectTransform>(),
                new Vector2(1f, 1f),
                new Vector2(-34f, -98f),
                new Vector2(52f, 52f)
            );

            AddBorder(backpack.gameObject, orange);
        }
    }

    private void SwitchWeapon(int direction)
    {
        if (weapons == null ||
            weapons.switching ||
            Time.timeScale <= 0f)
            return;

        int current = weapons.currentWeapon;

        if (current < 1 || current > 9)
            current = direction > 0 ? 0 : 10;

        for (int step = 1; step <= 9; step++)
        {
            int index = current + direction * step;

            while (index < 1)
                index += 9;

            while (index > 9)
                index -= 9;

            if (index >= weapons.weaponOrder.Length)
                continue;

            GameObject weapon = weapons.weaponOrder[index];

            if (weapon == null)
                continue;

            WeaponBehavior behavior =
                weapon.GetComponent<WeaponBehavior>();

            if (behavior != null &&
                behavior.haveWeapon &&
                behavior.cycleSelect)
            {
                weapons.StartCoroutine(
                    weapons.SelectWeapon(index)
                );

                return;
            }
        }
    }

    // =========================================
    // LIMITED AMMUNITION
    // =========================================

    private void LimitAmmunition()
    {
        if (weapons == null || weapons.weaponOrder == null)
            return;

        for (int i = 2; i <= 8; i++)
        {
            if (i >= weapons.weaponOrder.Length)
                break;

            GameObject weapon = weapons.weaponOrder[i];

            if (weapon == null)
                continue;

            WeaponBehavior behavior =
                weapon.GetComponent<WeaponBehavior>();

            if (behavior == null)
                continue;

            int capacity = Mathf.Max(
                behavior.bulletsPerClip, 1
            );

            int magazines = rifleMagazines;

            if (i == 2)
                magazines = pistolMagazines;

            if (i == 3)
                magazines = shotgunMagazines;

            if (i == 7)
                magazines = sniperMagazines;

            int reserveLimit = capacity *
                Mathf.Max(magazines - 1, 0);

            if (i == 8)
                reserveLimit = bowArrows;

            behavior.maxAmmo = reserveLimit;

            behavior.ammo = Mathf.Clamp(
                behavior.ammo,
                0,
                reserveLimit
            );

            if (!ammoInitialized &&
                behavior.haveWeapon)
            {
                behavior.ammo = reserveLimit;
            }
        }

        ammoInitialized = true;
    }

    // =========================================
    // PAUSE MENU
    // =========================================

    private void CreatePauseMenu(Transform canvas)
    {
        RectTransform overlay = CreatePanel(
            canvas,
            "Tactical Pause Overlay",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            Vector2.zero,
            new Color(0f, 0f, 0f, 0.70f)
        );

        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = Vector2.zero;
        overlay.offsetMax = Vector2.zero;

        overlay.GetComponent<Image>().raycastTarget = true;

        pauseOverlay = overlay.gameObject;

        RectTransform menu = CreatePanel(
            overlay,
            "Pause Menu",
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(250f, 290f),
            dark
        );

        AddBorder(menu.gameObject, orange);

        CreateText(
            menu,
            "Pause Title",
            "GAME PAUSED",
            new Vector2(0f, 110f),
            new Vector2(225f, 35f),
            23,
            orange
        );

        CreateButton(
            menu,
            "Resume",
            "RESUME GAME",
            new Vector2(0f, 53f),
            new Vector2(210f, 40f),
            orange,
            ResumeGame
        );

        CreateButton(
            menu,
            "Restart",
            "RESTART MISSION",
            new Vector2(0f, 3f),
            new Vector2(210f, 40f),
            dark,
            RestartMission
        );

        CreateButton(
            menu,
            "Main Menu",
            "MAIN MENU",
            new Vector2(0f, -47f),
            new Vector2(210f, 40f),
            dark,
            ReturnToMenu
        );

        CreateButton(
            menu,
            "Quit",
            "QUIT MISSION",
            new Vector2(0f, -97f),
            new Vector2(210f, 40f),
            dark,
            QuitGame
        );

        pauseOverlay.SetActive(false);
    }

    private void UpdatePauseMenu()
    {
        if (pauseOverlay == null ||
            mission.PauseDialog == null)
            return;

        bool paused = IsActive(mission.PauseDialog);

        CanvasGroup group =
            mission.PauseDialog.GetComponent<CanvasGroup>();

        if (group == null)
        {
            group = mission.PauseDialog.AddComponent<CanvasGroup>();
        }

        if (paused)
        {
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            if (!pauseOverlay.activeSelf)
            {
                pauseOverlay.SetActive(true);
                pauseOverlay.transform.SetAsLastSibling();
            }
        }
        else
        {
            if (pauseOverlay.activeSelf)
                pauseOverlay.SetActive(false);
        }
    }

    private void ResumeGame()
    {
        mission.Resume();

        pauseOverlay.SetActive(false);
    }

    private void RestartMission()
    {
        Time.timeScale = 1f;

        mission.Restart();
    }

    private void ReturnToMenu()
    {
        Time.timeScale = 1f;

        mission.Home();
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;

        mission.back();

    }

    // =========================================
    // UI HELPERS
    // =========================================

    private RectTransform CreatePanel(
        Transform parent,
        string objectName,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject item = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        item.transform.SetParent(parent, false);

        RectTransform rect =
            item.GetComponent<RectTransform>();

        SetRect(rect, anchor, position, size);

        Image image = item.GetComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return rect;
    }

    private Text CreateText(
        Transform parent,
        string objectName,
        string content,
        Vector2 position,
        Vector2 size,
        int fontSize,
        Color color)
    {
        GameObject item = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Text)
        );

        item.transform.SetParent(parent, false);

        SetRect(
            item.GetComponent<RectTransform>(),
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Text text = item.GetComponent<Text>();

        text.font = uiFont;
        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = color;
        text.alignment = TextAnchor.MiddleCenter;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 8;
        text.resizeTextMaxSize = fontSize;
        text.raycastTarget = false;

        return text;
    }

    private void CreateButton(
        Transform parent,
        string objectName,
        string label,
        Vector2 position,
        Vector2 size,
        Color color,
        UnityEngine.Events.UnityAction action)
    {
        RectTransform rect = CreatePanel(
            parent,
            objectName,
            new Vector2(0.5f, 0.5f),
            position,
            size,
            color
        );

        Image image = rect.GetComponent<Image>();
        image.raycastTarget = true;

        Button button = rect.gameObject.AddComponent<Button>();

        button.targetGraphic = image;
        button.onClick.AddListener(action);

        CreateText(
            rect,
            "Label",
            label,
            Vector2.zero,
            size,
            15,
            Color.white
        );

        AddBorder(rect.gameObject, orange);
    }

    private void AddBorder(GameObject item, Color color)
    {
        Outline outline = item.GetComponent<Outline>();

        if (outline == null)
            outline = item.AddComponent<Outline>();

        outline.effectColor = color;
        outline.effectDistance = new Vector2(1f, -1f);
        outline.useGraphicAlpha = false;
    }

    private void SetRect(
        RectTransform rect,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        if (rect == null)
            return;

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }
}