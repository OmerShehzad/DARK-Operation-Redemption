// Complete replacement of DarkHUDTacticalFrames.cs. Unity 2017 compatible APIs.
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
[DefaultExecutionOrder(1200)]
public class DarkHUDTacticalFrames : MonoBehaviour
{
    private Transform hud;
    private Level1Controller mission;

    private bool mainStyled;
    private bool healthStyled;
    private bool pauseStyled;

    private Sprite wideFrame;
    private Sprite compactFrame;
    private Sprite circleFrame;
    private Sprite healthFrame;
    private Sprite buttonFrame;
    private Sprite ammoIcon;
    private Sprite leftArrow;
    private Sprite rightArrow;

    private Color orange =
        new Color(1f, 0.48f, 0.05f, 1f);

    private Color white =
        new Color(0.96f, 0.96f, 0.96f, 1f);

    private Color yellow =
        new Color(1f, 0.84f, 0.15f, 1f);

    private Font uiFont;

    // ==========================================
    // INITIALIZATION
    // ==========================================

    private void Start()
    {
        DarkHUDTacticalFrames[] copies = GetComponents<DarkHUDTacticalFrames>();
        if (copies.Length > 1 && copies[0] != this)
        {
            enabled = false;
            return;
        }
        hud = transform;

        mission = FindObjectOfType<Level1Controller>();

        uiFont =
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        GenerateGraphics();
    }

    private void LateUpdate()
    {
        if (hud == null)
            hud = transform;

        if (mission == null)
            mission = FindObjectOfType<Level1Controller>();

        if (!mainStyled)
        {
            Transform banner =
                KeepOne(hud, "Dynamic Mission Banner");

            if (banner != null)
            {
                StyleMissionBanner();
                StyleWeaponDisplay();
                StyleTimer();
                StyleBackpack();
                StylePauseButton();

                mainStyled = true;

                Debug.Log(
                    "DARK: Tactical HUD frames applied."
                );
            }
        }

        if (!healthStyled)
            StyleHealthPanel();

        if (!pauseStyled)
            StylePauseMenu();

        CleanRuntimeGraphics();
        StyleObjectiveText();
    }

    // ==========================================
    // GENERATE TACTICAL GRAPHICS
    // ==========================================

    private void GenerateGraphics()
    {
        wideFrame = GenerateFrame(
            1024, 192, 42, 5
        );

        compactFrame = GenerateFrame(
            512, 128, 23, 4
        );

        healthFrame = GenerateFrame(
            768, 160, 30, 4
        );

        buttonFrame = GenerateFrame(
            512, 112, 22, 3
        );

        circleFrame = GenerateCircleFrame(256);

        ammoIcon = GenerateAmmoIcon();

        leftArrow = GenerateArrow(false);

        rightArrow = GenerateArrow(true);
    }

    // ==========================================
    // MISSION OBJECTIVE PANEL
    // ==========================================

    private void StyleMissionBanner()
    {
        Transform banner =
            KeepOne(hud, "Dynamic Mission Banner");

        if (banner == null)
            return;

        ApplyFrame(banner, wideFrame);

        SetRect(
            banner,
            new Vector2(0.5f, 1f),
            new Vector2(0f, -34f),
            new Vector2(325f, 61f)
        );

        Transform number =
            KeepOne(banner, "Mission Number");

        if (number != null)
        {
            SetRect(
                number,
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, 16f),
                new Vector2(285f, 22f)
            );

            Text title = number.GetComponent<Text>();

            if (title != null)
            {
                title.color = white;
                title.fontSize = 19;
                title.fontStyle = FontStyle.Bold;
                title.resizeTextMaxSize = 19;
            }
        }

        Transform objective = KeepOne(banner, "Objective");

        if (objective != null)
        {
            SetRect(
                objective,
                new Vector2(0.5f, 0.5f),
                new Vector2(0f, -10f),
                new Vector2(295f, 30f)
            );

            Text text = objective.GetComponent<Text>();

            if (text != null)
            {
                text.fontSize = 15;
                text.resizeTextMaxSize = 15;
                text.resizeTextMinSize = 9;
                text.supportRichText = true;
                text.fontStyle = FontStyle.Bold;
            }
        }

        CreateDivider(
            banner,
            "Objective Divider",
            new Vector2(0f, 3f),
            new Vector2(245f, 0.8f)
        );
    }

    // ==========================================
    // OBJECTIVE TEXT COLORS
    // ==========================================

    // Keep the newest active instance, preserving its original listeners.
    private Transform KeepOne(Transform parent, string objectName)
    {
        if (parent == null) return null;
        Transform keep = null;
        for (int i = parent.childCount - 1; i >= 0; i--)
        {
            Transform child = parent.GetChild(i);
            if (child.name == objectName && child.gameObject.activeSelf)
            {
                keep = child;
                break;
            }
        }
        if (keep == null) return null;
        for (int i = 0; i < parent.childCount; i++)
        {
            Transform child = parent.GetChild(i);
            if (child.name == objectName && child != keep && child.gameObject.activeSelf)
                child.gameObject.SetActive(false);
        }
        return keep;
    }

    private void CleanRuntimeGraphics()
    {
        Transform old = hud.Find("Mission Banner");
        Transform banner = KeepOne(hud, "Dynamic Mission Banner");
        if (banner != null)
        {
            if (old != null) old.gameObject.SetActive(false);
            StyleMissionBanner();
        }
        Transform panel = hud.Find("Selected Weapon Display");
        if (panel != null)
        {
            StyleWeaponArrow(KeepOne(panel, "Previous Weapon"), leftArrow, new Vector2(-83f, 0f));
            StyleWeaponArrow(KeepOne(panel, "Next Weapon"), rightArrow, new Vector2(83f, 0f));
            KeepOne(panel, "Ammunition Icon");
        }
        if (mission != null && mission.Timer != null)
        {
            Transform timer = mission.Timer.transform;
            KeepOne(timer, "Stopwatch Icon");
            KeepOne(timer, "Time Left Label");
            ApplyFrame(timer, compactFrame);
            SetRect(timer, new Vector2(0.5f, 1f), new Vector2(0f, -89f), new Vector2(155f, 30f));
            // Do not choose or replace the original numeric Text: the elapsed timer owns it.
        }
        Transform health = hud.Find("Modern Health Bar");
        if (health != null)
        {
            KeepOne(health, "Medical Icon");
            ApplyFrame(health, healthFrame);
            AddHealthSegments(health);
        }
    }

    // Add thin separators over the existing live fill, without replacing it.
    private void AddHealthSegments(Transform health)
    {
        if (health.Find("Tactical Health Separators") != null) return;
        GameObject group = new GameObject("Tactical Health Separators", typeof(RectTransform));
        group.transform.SetParent(health, false);
        SetRect(group.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -10f), new Vector2(160f, 9f));
        for (int i = 1; i < 6; i++)
        {
            GameObject line = new GameObject("Segment " + i, typeof(RectTransform), typeof(Image));
            line.transform.SetParent(group.transform, false);
            SetRect(line.transform, new Vector2(0.5f, 0.5f), new Vector2(-80f + i * 160f / 6f, 0f), new Vector2(1.2f, 9f));
            Image image = line.GetComponent<Image>();
            image.color = new Color(0.035f, 0.035f, 0.045f, 0.9f);
            image.raycastTarget = false;
        }
    }

    private void StyleObjectiveText()
    {
        Transform banner =
            KeepOne(hud, "Dynamic Mission Banner");

        if (banner == null)
            return;

        Transform objective = KeepOne(banner, "Objective");

        if (objective == null)
            return;

        Text text = objective.GetComponent<Text>();

        if (text == null)
            return;

        string content = text.text;

        if (content.Contains("<color="))
        {
            text.color = white;
            return;
        }

        if (content == "MISSION COMPLETE")
        {
            text.color = Color.green;
            return;
        }

        if (content == "MISSION FAILED")
        {
            text.color = Color.red;
            return;
        }

        text.color = white;

        if (content.StartsWith("ELIMINATE ALL ENEMIES"))
        {
            string prefix = "ELIMINATE ALL ENEMIES";

            string count =
                content.Substring(prefix.Length).Trim();

            text.text =
                prefix + "   " +
                "<color=#FFD633>" +
                count +
                "</color>";
        }
        else if (content.Contains("\n"))
        {
            string[] parts = content.Split('\n');

            if (parts.Length >= 2)
            {
                text.text =
                    parts[0] +
                    "\n<color=#FFD633>" +
                    parts[1] +
                    "</color>";
            }
        }
    }

    // ==========================================
    // TIMER PANEL
    // ==========================================

    private void StyleTimer()
    {
        if (mission == null || mission.Timer == null)
            return;

        Transform timer = mission.Timer.transform;

        ApplyFrame(timer, compactFrame);

        SetRect(
            timer,
            new Vector2(0.5f, 1f),
            new Vector2(0f, -89f),
            new Vector2(155f, 30f)
        );

        Transform clock =
            KeepOne(timer, "Stopwatch Icon");

        if (clock != null)
        {
            SetRect(
                clock,
                new Vector2(0.5f, 0.5f),
                new Vector2(-56f, 0f),
                new Vector2(21f, 21f)
            );
        }

        Transform label =
            KeepOne(timer, "Time Left Label");

        if (label != null)
        {
            SetRect(
                label,
                new Vector2(0.5f, 0.5f),
                new Vector2(-20f, 0f),
                new Vector2(46f, 25f)
            );

            Text text = label.GetComponent<Text>();

            if (text != null)
            {
                text.text = "TIME";
                text.color = white;
                text.fontSize = 12;
                text.resizeTextMaxSize = 12;
            }
        }

        Text[] texts =
            timer.GetComponentsInChildren<Text>(true);

        foreach (Text text in texts)
        {
            if (!text.gameObject.activeSelf || text.gameObject.name == "Time Left Label")
                continue;

            SetRect(
                text.transform,
                new Vector2(0.5f, 0.5f),
                new Vector2(30f, 0f),
                new Vector2(62f, 27f)
            );

            text.fontSize = 19;
            text.resizeTextMaxSize = 19;
            text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter;
        }
    }

    // ==========================================
    // WEAPON DISPLAY
    // ==========================================

    private void StyleWeaponDisplay()
    {
        Transform panel =
            hud.Find("Selected Weapon Display");

        if (panel == null)
            return;

        ApplyFrame(panel, compactFrame);

        SetRect(
            panel,
            new Vector2(1f, 1f),
            new Vector2(-105f, -37f),
            new Vector2(195f, 62f)
        );

        Transform icon =
            panel.Find("Selected Weapon Icon");

        if (icon != null)
        {
            SetRect(
                icon,
                new Vector2(0.5f, 0.5f),
                new Vector2(-39f, 10f),
                new Vector2(65f, 30f)
            );
        }

        Transform name =
            panel.Find("Weapon Name");

        if (name != null)
        {
            SetRect(
                name,
                new Vector2(0.5f, 0.5f),
                new Vector2(34f, 12f),
                new Vector2(80f, 22f)
            );

            Text text = name.GetComponent<Text>();

            if (text != null)
            {
                text.fontSize = 15;
                text.resizeTextMaxSize = 15;
                text.color = white;
                text.alignment = TextAnchor.MiddleCenter;
            }
        }

        Transform ammo =
            panel.Find("Ammo Counter");

        if (ammo != null)
        {
            SetRect(
                ammo,
                new Vector2(0.5f, 0.5f),
                new Vector2(18f, -15f),
                new Vector2(95f, 24f)
            );

            Text text = ammo.GetComponent<Text>();

            if (text != null)
            {
                text.fontSize = 19;
                text.resizeTextMaxSize = 19;
                text.color = white;
                text.alignment = TextAnchor.MiddleCenter;
            }
        }

        CreateDivider(
            panel,
            "Weapon Divider",
            new Vector2(0f, -3f),
            new Vector2(145f, 0.8f)
        );

        AddGraphic(
            panel,
            "Ammunition Icon",
            ammoIcon,
            new Vector2(-53f, -15f),
            new Vector2(23f, 23f)
        );

        StyleWeaponArrow(
            KeepOne(panel, "Previous Weapon"),
            leftArrow,
            new Vector2(-83f, 0f)
        );

        StyleWeaponArrow(
            KeepOne(panel, "Next Weapon"),
            rightArrow,
            new Vector2(83f, 0f)
        );
    }

    private void StyleWeaponArrow(
        Transform arrow,
        Sprite sprite,
        Vector2 position)
    {
        if (arrow == null)
            return;

        RemoveOutline(arrow.gameObject);

        SetRect(
            arrow,
            new Vector2(0.5f, 0.5f),
            position,
            new Vector2(20f, 36f)
        );

        Image image = arrow.GetComponent<Image>();

        if (image != null)
        {
            image.sprite = sprite;
            image.type = Image.Type.Simple;
            image.color = Color.white;
            image.preserveAspect = true;
        }

        foreach (Text label in arrow.GetComponentsInChildren<Text>(true))
            if (label.gameObject != arrow.gameObject) label.gameObject.SetActive(false);

        Button button = arrow.GetComponent<Button>();

        if (button != null)
        {
            ColorBlock colors = button.colors;

            colors.normalColor = Color.white;
            colors.highlightedColor = yellow;
            colors.pressedColor = orange;
            colors.disabledColor = Color.gray;

            button.colors = colors;
        }
    }

    // ==========================================
    // CIRCULAR BACKPACK
    // ==========================================

    private void StyleBackpack()
    {
        Transform bag =
            hud.Find("Inventory Toggle");

        if (bag == null)
            return;

        ApplyFrame(bag, circleFrame);

        SetRect(
            bag,
            new Vector2(1f, 1f),
            new Vector2(-38f, -108f),
            new Vector2(61f, 61f)
        );

        Transform icon =
            bag.Find("Backpack Icon");

        if (icon != null)
        {
            SetRect(
                icon,
                new Vector2(0.5f, 0.5f),
                Vector2.zero,
                new Vector2(35f, 35f)
            );
        }

        Button button = bag.GetComponent<Button>();

        if (button != null)
        {
            ColorBlock colors = button.colors;

            colors.normalColor = Color.white;
            colors.highlightedColor = Color.white;
            colors.pressedColor =
                new Color(0.8f, 0.8f, 0.8f);

            button.colors = colors;
        }
    }

    // ==========================================
    // HEALTH PANEL
    // ==========================================

    private void StyleHealthPanel()
    {
        Transform health =
            hud.Find("Modern Health Bar");

        if (health == null)
            return;

        ApplyFrame(health, healthFrame);

        SetRect(
            health,
            new Vector2(0f, 0f),
            new Vector2(108f, 34f),
            new Vector2(200f, 43f)
        );

        Text[] labels =
            health.GetComponentsInChildren<Text>(true);

        foreach (Text text in labels)
        {
            if (text.text == "HEALTH")
            {
                SetRect(
                    text.transform,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(-46f, 10f),
                    new Vector2(68f, 18f)
                );

                text.color = white;
                text.fontSize = 13;
                text.resizeTextMaxSize = 13;
            }
            else if (text.text.Contains("/"))
            {
                SetRect(
                    text.transform,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(48f, 10f),
                    new Vector2(85f, 18f)
                );

                text.fontSize = 13;
                text.resizeTextMaxSize = 13;
                text.color = white;
            }
        }

        Transform medical =
            KeepOne(health, "Medical Icon");

        if (medical != null)
        {
            SetRect(
                medical,
                new Vector2(0.5f, 0.5f),
                new Vector2(-84f, 10f),
                new Vector2(15f, 15f)
            );

            Image image = medical.GetComponent<Image>();

            if (image != null)
            {
                image.color =
                    new Color(0.75f, 0.025f, 0.025f);
            }
        }

        // Existing health fill remains controlled
        // by DarkHUDController.

        healthStyled = true;
    }

    // ==========================================
    // PAUSE BUTTON
    // ==========================================

    private void StylePauseButton()
    {
        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig == null)
            return;

        Transform panel =
            rig.transform.Find("CF2-Canvas/CF2-Panel");

        if (panel == null)
            return;

        Transform pause = panel.Find("pause");

        if (pause == null)
            return;

        // Move pause into the space previously occupied
        // by the blue back arrow.

        SetRect(
            pause,
            new Vector2(0f, 1f),
            new Vector2(155f, -30f),
            new Vector2(42f, 42f)
        );

        Image image = pause.GetComponent<Image>();

        if (image != null)
        {
            ApplyFrame(pause, circleFrame);

            AddGraphic(
                pause,
                "Tactical Pause Icon",
                GeneratePauseIcon(),
                Vector2.zero,
                new Vector2(22f, 24f)
            );
        }
    }

    // ==========================================
    // PAUSE MENU STYLING
    // ==========================================

    private void StylePauseMenu()
    {
        if (hud.parent == null)
            return;

        Transform overlay =
            hud.parent.Find("Tactical Pause Overlay");

        if (overlay == null)
            return;

        Transform menu = overlay.Find("Pause Menu");

        if (menu == null)
            return;

        ApplyFrame(menu, healthFrame);

        SetRect(
            menu,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(270f, 310f)
        );

        Transform title = menu.Find("Pause Title");

        if (title != null)
        {
            Text text = title.GetComponent<Text>();

            if (text != null)
            {
                text.color = orange;
                text.fontSize = 23;
                text.resizeTextMaxSize = 23;
            }
        }

        StylePauseMenuButton(menu.Find("Resume"), true);
        StylePauseMenuButton(menu.Find("Restart"), false);
        StylePauseMenuButton(menu.Find("Main Menu"), false);
        StylePauseMenuButton(menu.Find("Quit"), false);

        pauseStyled = true;
    }

    private void StylePauseMenuButton(
        Transform item,
        bool primary)
    {
        if (item == null)
            return;

        ApplyFrame(item, buttonFrame);

        Button button = item.GetComponent<Button>();

        if (button != null)
        {
            ColorBlock colors = button.colors;

            colors.normalColor = Color.white;
            colors.highlightedColor =
                new Color(1f, 0.85f, 0.65f);

            colors.pressedColor =
                new Color(0.7f, 0.7f, 0.7f);

            button.colors = colors;
        }

        Text[] texts =
            item.GetComponentsInChildren<Text>(true);

        foreach (Text text in texts)
        {
            text.color = primary ? yellow : white;

            text.fontSize = 16;
            text.resizeTextMaxSize = 16;
        }
    }

    // ==========================================
    // TACTICAL FRAME GENERATOR
    // ==========================================

    private Sprite GenerateFrame(
        int width,
        int height,
        int bevel,
        int thickness)
    {
        Texture2D texture = new Texture2D(
            width,
            height,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;

        Color[] pixels = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;

                if (!InsideFrame(
                    x, y, width, height, bevel, 0))
                {
                    pixels[index] = Color.clear;
                    continue;
                }

                float vertical =
                    (float)y / (height - 1);

                float shade = Mathf.Lerp(
                    0.025f, 0.105f, vertical
                );

                Color fill = new Color(
                    shade,
                    shade,
                    shade + 0.012f,
                    0.96f
                );

                bool inner = InsideFrame(
                    x,
                    y,
                    width,
                    height,
                    bevel,
                    thickness
                );

                bool deeper = InsideFrame(
                    x,
                    y,
                    width,
                    height,
                    bevel,
                    thickness + 3
                );

                if (!inner)
                {
                    float metallic =
                        Mathf.Lerp(0.65f, 1f, vertical);

                    pixels[index] = new Color(
                        metallic,
                        metallic * 0.43f,
                        metallic * 0.035f,
                        1f
                    );
                }
                else if (!deeper)
                {
                    pixels[index] =
                        new Color(
                            0.55f,
                            0.55f,
                            0.57f,
                            1f
                        );
                }
                else
                {
                    pixels[index] = fill;
                }
            }
        }

        texture.SetPixels(pixels);
        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, width, height),
            new Vector2(0.5f, 0.5f),
            100f
        );
    }

    private bool InsideFrame(
        int x,
        int y,
        int width,
        int height,
        int bevel,
        int inset)
    {
        if (x < inset ||
            y < inset ||
            x >= width - inset ||
            y >= height - inset)
        {
            return false;
        }

        int adjustedBevel =
            Mathf.Max(0, bevel - inset);

        int left = x - inset;
        int right = width - 1 - inset - x;

        int bottom = y - inset;
        int top = height - 1 - inset - y;

        if (left + bottom < adjustedBevel)
            return false;

        if (left + top < adjustedBevel)
            return false;

        if (right + bottom < adjustedBevel)
            return false;

        if (right + top < adjustedBevel)
            return false;

        return true;
    }

    // ==========================================
    // CIRCULAR TACTICAL FRAME
    // ==========================================

    private Sprite GenerateCircleFrame(int size)
    {
        Texture2D texture = new Texture2D(
            size,
            size,
            TextureFormat.RGBA32,
            false
        );

        texture.filterMode = FilterMode.Bilinear;

        Vector2 center =
            new Vector2(size / 2f, size / 2f);

        float radius = size / 2f - 3f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float distance = Vector2.Distance(
                    new Vector2(x, y),
                    center
                );

                Color color = Color.clear;

                if (distance <= radius)
                {
                    float shade =
                        Mathf.Lerp(
                            0.03f,
                            0.15f,
                            (float)y / size
                        );

                    color = new Color(
                        shade,
                        shade,
                        shade,
                        0.97f
                    );

                    if (distance > radius - 7f)
                    {
                        color = new Color(
                            1f, 0.48f, 0.04f, 1f
                        );
                    }
                    else if (distance > radius - 11f)
                    {
                        color = new Color(
                            0.65f, 0.65f, 0.65f, 1f
                        );
                    }
                }

                texture.SetPixel(x, y, color);
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, size, size),
            new Vector2(0.5f, 0.5f)
        );
    }

    // ==========================================
    // AMMUNITION GRAPHIC
    // ==========================================

    private Sprite GenerateAmmoIcon()
    {
        Texture2D texture = new Texture2D(
            96, 96, TextureFormat.RGBA32, false
        );

        ClearTexture(texture);

        for (int i = 0; i < 3; i++)
        {
            int startX = 14 + i * 25;

            for (int x = 0; x < 17; x++)
            {
                for (int y = 15; y < 67; y++)
                {
                    texture.SetPixel(
                        startX + x,
                        y,
                        new Color(
                            1f, 0.68f, 0.12f, 1f
                        )
                    );
                }
            }

            for (int y = 67; y < 86; y++)
            {
                int inset = (y - 67) / 2;

                for (int x = inset;
                    x < 17 - inset; x++)
                {
                    texture.SetPixel(
                        startX + x,
                        y,
                        new Color(
                            1f, 0.86f, 0.35f, 1f
                        )
                    );
                }
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 96, 96),
            new Vector2(0.5f, 0.5f)
        );
    }

    // ==========================================
    // WEAPON SWITCHING ARROWS
    // ==========================================

    private Sprite GenerateArrow(bool right)
    {
        Texture2D texture = new Texture2D(
            64, 96, TextureFormat.RGBA32, false
        );

        ClearTexture(texture);

        for (int y = 12; y < 84; y++)
        {
            float distance =
                Mathf.Abs(y - 48f);

            int width =
                Mathf.RoundToInt(
                    26f - distance * 0.62f
                );

            if (width <= 0)
                continue;

            for (int x = 0; x < width; x++)
            {
                int px = right
                    ? 18 + x
                    : 45 - x;

                texture.SetPixel(
                    px, y, Color.white
                );
            }
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 64, 96),
            new Vector2(0.5f, 0.5f)
        );
    }

    // ==========================================
    // PAUSE SYMBOL
    // ==========================================

    private Sprite GeneratePauseIcon()
    {
        Texture2D texture = new Texture2D(
            64, 64, TextureFormat.RGBA32, false
        );

        ClearTexture(texture);

        for (int y = 10; y < 54; y++)
        {
            for (int x = 13; x < 26; x++)
                texture.SetPixel(x, y, Color.white);

            for (int x = 38; x < 51; x++)
                texture.SetPixel(x, y, Color.white);
        }

        texture.Apply();

        return Sprite.Create(
            texture,
            new Rect(0, 0, 64, 64),
            new Vector2(0.5f, 0.5f)
        );
    }

    // ==========================================
    // UI HELPERS
    // ==========================================

    private void ApplyFrame(
        Transform item,
        Sprite sprite)
    {
        if (item == null || sprite == null)
            return;

        RemoveOutline(item.gameObject);

        Image image = item.GetComponent<Image>();

        if (image == null)
            image = item.gameObject.AddComponent<Image>();

        image.sprite = sprite;
        image.type = Image.Type.Simple;

        // White prevents unwanted orange tinting.

        image.color = Color.white;

        image.preserveAspect = false;

        image.raycastTarget =
            item.GetComponent<Button>() != null;
    }

    private void RemoveOutline(GameObject item)
    {
        Outline[] outlines =
            item.GetComponents<Outline>();

        foreach (Outline outline in outlines)
        {
            outline.enabled = false;
        }
    }

    private void AddGraphic(
        Transform parent,
        string objectName,
        Sprite sprite,
        Vector2 position,
        Vector2 size)
    {
        Transform existing = parent.Find(objectName);

        GameObject item;

        if (existing == null)
        {
            item = new GameObject(
                objectName,
                typeof(RectTransform),
                typeof(Image)
            );

            item.transform.SetParent(parent, false);
        }
        else
        {
            item = existing.gameObject;
        }

        SetRect(
            item.transform,
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Image image = item.GetComponent<Image>();

        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    private void CreateDivider(
        Transform parent,
        string objectName,
        Vector2 position,
        Vector2 size)
    {
        if (parent.Find(objectName) != null)
            return;

        GameObject line = new GameObject(
            objectName,
            typeof(RectTransform),
            typeof(Image)
        );

        line.transform.SetParent(parent, false);

        SetRect(
            line.transform,
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Image image = line.GetComponent<Image>();

        image.color =
            new Color(0.65f, 0.65f, 0.65f, 0.7f);

        image.raycastTarget = false;
    }

    private void ClearTexture(Texture2D texture)
    {
        Color32[] pixels =
            new Color32[
                texture.width * texture.height
            ];

        texture.SetPixels32(pixels);
    }

    private void SetRect(
        Transform item,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        if (item == null)
            return;

        RectTransform rect =
            item.GetComponent<RectTransform>();

        if (rect == null)
            return;

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;

        rect.pivot =
            new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }
}