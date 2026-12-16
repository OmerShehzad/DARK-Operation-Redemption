using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public class DarkHUDVisualUpgrade : EditorWindow
{
    private static Color dark =
        new Color(0.04f, 0.04f, 0.04f, 0.85f);

    private static Color orange =
        new Color(1f, 0.48f, 0f, 1f);

    private static string iconFolder =
        "Assets/DarkHUDIcons";

    private static string[] weaponNames =
    {
        "Knife", "Pistol", "Shotgun",
        "MP5", "AK47", "M4",
        "Sniper", "Bow", "Katana"
    };

    [MenuItem("Dark Tools/HUD Modernization/Apply Visual Upgrade")]
    public static void ApplyUpgrade()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "Exit Play Mode first.",
                "OK"
            );
            return;
        }

        GameObject canvas = GameObject.Find("Canvas");

        if (canvas == null)
        {
            Debug.LogWarning("Gameplay Canvas not found.");
            return;
        }

        Transform root =
            canvas.transform.Find("Dark Modern HUD");

        if (root == null)
        {
            Debug.LogWarning("Modern HUD not found.");
            return;
        }

        DarkHUDController controller =
            root.GetComponent<DarkHUDController>();

        if (controller == null)
        {
            Debug.LogWarning("HUD controller not found.");
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(
            canvas,
            "Final HUD Upgrade"
        );

        CreateIconFolder();

        // ==========================================
        // GENERATE WEAPON ICONS
        // ==========================================

        controller.weaponIcons = new Sprite[9];

        for (int i = 0; i < 9; i++)
        {
            controller.weaponIcons[i] =
                GenerateWeaponIcon(i);
        }

        // ==========================================
        // SELECTED WEAPON DISPLAY
        // ==========================================

        Transform weaponDisplay =
            root.Find("Selected Weapon Display");

        if (weaponDisplay != null)
        {
            SetRect(
                weaponDisplay,
                new Vector2(1f, 1f),
                new Vector2(-90f, -32f),
                new Vector2(160f, 48f)
            );

            SetBackground(weaponDisplay, dark);

            SetRect(
                weaponDisplay.Find("Selected Weapon Icon"),
                new Vector2(0.5f, 0.5f),
                new Vector2(-52f, 0f),
                new Vector2(48f, 36f)
            );

            SetRect(
                weaponDisplay.Find("Weapon Name"),
                new Vector2(0.5f, 0.5f),
                new Vector2(25f, 10f),
                new Vector2(100f, 20f)
            );

            SetRect(
                weaponDisplay.Find("Ammo Counter"),
                new Vector2(0.5f, 0.5f),
                new Vector2(25f, -11f),
                new Vector2(100f, 20f)
            );
        }

        // ==========================================
        // BACKPACK ICON
        // ==========================================

        Transform bag = root.Find("Inventory Toggle");

        if (bag != null)
        {
            Transform label = bag.Find("Label");

            if (label != null)
                label.gameObject.SetActive(false);

            Sprite backpack = GenerateBackpackIcon();

            AddIcon(
                bag,
                "Backpack Icon",
                backpack,
                Vector2.zero,
                new Vector2(34f, 34f)
            );

            SetBackground(bag, dark);
        }

        // ==========================================
        // WEAPON INVENTORY ICONS
        // ==========================================

        Transform inventory =
            root.Find("Weapon Inventory");

        if (inventory != null)
        {
            SetRect(
                inventory,
                new Vector2(0.5f, 0f),
                new Vector2(0f, 49f),
                new Vector2(540f, 86f)
            );

            for (int i = 0; i < 9; i++)
            {
                Transform slot = inventory.Find(
                    "Weapon " + (i + 1) +
                    " - " + weaponNames[i]
                );

                if (slot == null)
                    continue;

                SetRect(
                    slot,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(-232f + i * 58f, -9f),
                    new Vector2(54f, 52f)
                );

                AddIcon(
                    slot,
                    "Weapon Icon",
                    controller.weaponIcons[i],
                    new Vector2(0f, 7f),
                    new Vector2(44f, 28f)
                );

                Transform label = slot.Find("Label");

                SetRect(
                    label,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0f, -17f),
                    new Vector2(51f, 14f)
                );

                if (label != null)
                {
                    Text text = label.GetComponent<Text>();

                    if (text != null)
                    {
                        text.fontSize = 10;
                        text.resizeTextMinSize = 7;
                        text.resizeTextMaxSize = 10;
                        text.color = Color.white;
                    }
                }
            }

            inventory.gameObject.SetActive(false);
        }

        // ==========================================
        // COMBAT BUTTON SPACING
        // ==========================================

        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig != null)
        {
            Undo.RegisterFullObjectHierarchyUndo(
                rig,
                "Improve Combat Controls"
            );

            Transform panel = rig.transform.Find(
                "CF2-Canvas/CF2-Panel"
            );

            if (panel != null)
            {
                SetRect(
                    panel.Find("Button-Reload"),
                    new Vector2(1f, 0f),
                    new Vector2(-265f, 115f),
                    new Vector2(60f, 60f)
                );

                SetRect(
                    panel.Find("Button-Grenade"),
                    new Vector2(1f, 0f),
                    new Vector2(-265f, 190f),
                    new Vector2(60f, 60f)
                );

                // Preserve existing sprite animator settings.

                Transform timer = panel.Find("Timer");

                if (timer != null)
                {
                    Image image = timer.GetComponent<Image>();

                    if (image != null)
                        image.color = dark;
                }
            }
        }

        // ==========================================
        // MISSION BANNER
        // ==========================================

        Transform banner = root.Find("Mission Banner");

        if (banner == null)
        {
            GameObject bannerObject = new GameObject(
                "Mission Banner",
                typeof(RectTransform),
                typeof(Image)
            );

            bannerObject.transform.SetParent(root, false);

            Undo.RegisterCreatedObjectUndo(
                bannerObject,
                "Create Mission Banner"
            );

            banner = bannerObject.transform;
        }

        SetRect(
            banner,
            new Vector2(0.5f, 1f),
            new Vector2(0f, -25f),
            new Vector2(240f, 30f)
        );

        SetBackground(banner, dark);

        Image bannerImage = banner.GetComponent<Image>();
        bannerImage.raycastTarget = false;

        Transform missionLabel = banner.Find("Mission Label");

        if (missionLabel == null)
        {
            GameObject labelObject = new GameObject(
                "Mission Label",
                typeof(RectTransform),
                typeof(Text)
            );

            labelObject.transform.SetParent(banner, false);

            missionLabel = labelObject.transform;
        }

        SetRect(
            missionLabel,
            new Vector2(0.5f, 0.5f),
            Vector2.zero,
            new Vector2(230f, 26f)
        );

        Text missionText = missionLabel.GetComponent<Text>();

        missionText.font =
            Resources.GetBuiltinResource<Font>("Arial.ttf");

        missionText.text = "MISSION OBJECTIVE";
        missionText.color = orange;
        missionText.fontSize = 14;
        missionText.fontStyle = FontStyle.Bold;
        missionText.alignment = TextAnchor.MiddleCenter;
        missionText.raycastTarget = false;

        // ==========================================
        // COMPLETE UPGRADE
        // ==========================================

        EditorUtility.SetDirty(controller);

        EditorSceneManager.MarkSceneDirty(canvas.scene);

        AssetDatabase.SaveAssets();

        Selection.activeGameObject = root.gameObject;

        Debug.Log("DARK HUD: Final visual upgrade applied.");

        EditorUtility.DisplayDialog(
            "Dark HUD",
            "Final visual upgrade applied.\n\n" +
            "9 weapon icons generated.\n" +
            "Backpack icon generated.\n" +
            "Combat button spacing improved.\n" +
            "Mission banner created.\n\n" +
            "Existing gameplay controls preserved.",
            "OK"
        );
    }

    // ==========================================
    // CREATE ICON FOLDER
    // ==========================================

    private static void CreateIconFolder()
    {
        if (!AssetDatabase.IsValidFolder(iconFolder))
        {
            AssetDatabase.CreateFolder(
                "Assets",
                "DarkHUDIcons"
            );
        }
    }

    // ==========================================
    // WEAPON ICON GENERATOR
    // ==========================================

    private static Sprite GenerateWeaponIcon(int index)
    {
        Texture2D tex = new Texture2D(
            128, 64, TextureFormat.RGBA32, false
        );

        ClearTexture(tex);

        switch (index)
        {
            case 0: // Knife

                DrawLine(tex, 25, 15, 100, 48, 8);
                DrawLine(tex, 12, 10, 35, 21, 10);
                DrawLine(tex, 28, 30, 39, 10, 4);
                break;

            case 1: // Pistol

                DrawRect(tex, 25, 35, 80, 11);
                DrawRect(tex, 28, 29, 56, 8);
                DrawLine(tex, 43, 31, 31, 10, 13);
                DrawRect(tex, 53, 18, 20, 4);
                break;

            case 2: // Shotgun

                DrawRect(tex, 28, 32, 96, 7);
                DrawRect(tex, 48, 24, 37, 8);
                DrawLine(tex, 30, 34, 8, 18, 12);
                DrawLine(tex, 44, 30, 37, 15, 6);
                break;

            case 3: // MP5

                DrawRect(tex, 30, 30, 65, 12);
                DrawRect(tex, 94, 34, 27, 5);
                DrawLine(tex, 30, 34, 7, 24, 6);
                DrawLine(tex, 59, 30, 53, 9, 10);
                DrawLine(tex, 41, 31, 36, 13, 8);
                break;

            case 4: // AK47

                DrawRect(tex, 28, 32, 68, 12);
                DrawRect(tex, 96, 36, 28, 5);
                DrawLine(tex, 28, 35, 5, 24, 11);
                DrawLine(tex, 65, 32, 68, 16, 12);
                DrawLine(tex, 68, 16, 81, 8, 12);
                DrawLine(tex, 43, 32, 36, 15, 8);
                break;

            case 5: // M4

                DrawRect(tex, 28, 30, 70, 12);
                DrawRect(tex, 98, 35, 25, 5);
                DrawLine(tex, 29, 35, 5, 27, 9);
                DrawRect(tex, 62, 10, 12, 22);
                DrawLine(tex, 43, 30, 36, 13, 8);
                DrawRect(tex, 54, 43, 27, 5);
                break;

            case 6: // Sniper

                DrawRect(tex, 25, 28, 76, 10);
                DrawRect(tex, 100, 32, 26, 5);
                DrawLine(tex, 25, 32, 5, 19, 12);
                DrawRect(tex, 49, 45, 36, 8);
                DrawRect(tex, 55, 37, 5, 9);
                DrawRect(tex, 74, 37, 5, 9);
                DrawLine(tex, 45, 29, 40, 12, 7);
                break;

            case 7: // Bow

                DrawLine(tex, 30, 6, 68, 15, 5);
                DrawLine(tex, 68, 15, 85, 32, 5);
                DrawLine(tex, 85, 32, 68, 49, 5);
                DrawLine(tex, 68, 49, 30, 58, 5);
                DrawLine(tex, 30, 6, 30, 58, 2);
                DrawLine(tex, 15, 32, 107, 32, 3);
                DrawLine(tex, 107, 32, 97, 39, 3);
                DrawLine(tex, 107, 32, 97, 25, 3);
                break;

            case 8: // Katana

                DrawLine(tex, 30, 15, 102, 42, 5);
                DrawLine(tex, 102, 42, 119, 55, 4);
                DrawLine(tex, 8, 7, 30, 15, 9);
                DrawLine(tex, 24, 25, 35, 6, 4);
                break;
        }

        tex.Apply();

        return SaveIcon(
            tex,
            weaponNames[index] + ".png"
        );
    }

    // ==========================================
    // BACKPACK ICON GENERATOR
    // ==========================================

    private static Sprite GenerateBackpackIcon()
    {
        Texture2D tex = new Texture2D(
            64, 64, TextureFormat.RGBA32, false
        );

        ClearTexture(tex);

        DrawRect(tex, 13, 8, 38, 43);
        DrawRect(tex, 20, 51, 24, 5);
        DrawRect(tex, 20, 48, 5, 8);
        DrawRect(tex, 39, 48, 5, 8);

        // Main compartment outline.

        CutRect(tex, 18, 29, 28, 17);
        CutRect(tex, 19, 13, 26, 10);

        DrawRect(tex, 28, 32, 8, 5);

        tex.Apply();

        return SaveIcon(tex, "Backpack.png");
    }

    // ==========================================
    // TEXTURE DRAWING HELPERS
    // ==========================================

    private static void ClearTexture(Texture2D tex)
    {
        Color32[] pixels =
            new Color32[tex.width * tex.height];

        tex.SetPixels32(pixels);
    }

    private static void DrawRect(
        Texture2D tex,
        int x, int y,
        int width, int height)
    {
        for (int px = x; px < x + width; px++)
        {
            for (int py = y; py < y + height; py++)
            {
                if (px >= 0 && px < tex.width &&
                    py >= 0 && py < tex.height)
                {
                    tex.SetPixel(px, py, Color.white);
                }
            }
        }
    }

    private static void CutRect(
        Texture2D tex,
        int x, int y,
        int width, int height)
    {
        for (int px = x; px < x + width; px++)
        {
            for (int py = y; py < y + height; py++)
            {
                if (px >= 0 && px < tex.width &&
                    py >= 0 && py < tex.height)
                {
                    tex.SetPixel(px, py, Color.clear);
                }
            }
        }
    }

    private static void DrawLine(
        Texture2D tex,
        int x1, int y1,
        int x2, int y2,
        int thickness)
    {
        int steps = Mathf.Max(
            Mathf.Abs(x2 - x1),
            Mathf.Abs(y2 - y1)
        );

        if (steps == 0)
            return;

        for (int i = 0; i <= steps; i++)
        {
            float t = (float)i / steps;

            int x = Mathf.RoundToInt(
                Mathf.Lerp(x1, x2, t)
            );

            int y = Mathf.RoundToInt(
                Mathf.Lerp(y1, y2, t)
            );

            DrawRect(
                tex,
                x - thickness / 2,
                y - thickness / 2,
                thickness,
                thickness
            );
        }
    }

    // ==========================================
    // SAVE GENERATED PNG AND IMPORT AS SPRITE
    // ==========================================

    private static Sprite SaveIcon(
        Texture2D tex,
        string filename)
    {
        string path = iconFolder + "/" + filename;

        System.IO.File.WriteAllBytes(
            path,
            tex.EncodeToPNG()
        );

        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(
            path,
            ImportAssetOptions.ForceUpdate
        );

        TextureImporter importer =
            AssetImporter.GetAtPath(path)
            as TextureImporter;

        if (importer != null)
        {
            importer.textureType =
                TextureImporterType.Sprite;

            importer.spriteImportMode =
                SpriteImportMode.Single;

            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;

            importer.filterMode =
                FilterMode.Bilinear;

            importer.SaveAndReimport();
        }

        return AssetDatabase.LoadAssetAtPath<Sprite>(
            path
        );
    }

    // ==========================================
    // ADD ICON TO EXISTING UI
    // ==========================================

    private static void AddIcon(
        Transform parent,
        string objectName,
        Sprite sprite,
        Vector2 position,
        Vector2 size)
    {
        Transform existing = parent.Find(objectName);

        GameObject iconObject;

        if (existing == null)
        {
            iconObject = new GameObject(
                objectName,
                typeof(RectTransform),
                typeof(Image)
            );

            iconObject.transform.SetParent(parent, false);

            Undo.RegisterCreatedObjectUndo(
                iconObject,
                "Add HUD Icon"
            );
        }
        else
        {
            iconObject = existing.gameObject;
        }

        SetRect(
            iconObject.transform,
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Image image =
            iconObject.GetComponent<Image>();

        image.sprite = sprite;
        image.color = Color.white;
        image.preserveAspect = true;
        image.raycastTarget = false;
    }

    // ==========================================
    // RECT TRANSFORM HELPER
    // ==========================================

    private static void SetRect(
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
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;

        EditorUtility.SetDirty(rect);
    }

    private static void SetBackground(
        Transform item,
        Color color)
    {
        if (item == null)
            return;

        Image image = item.GetComponent<Image>();

        if (image != null)
            image.color = color;
    }
}