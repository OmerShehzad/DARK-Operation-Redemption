using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;

public class DarkHUDBuilder : EditorWindow
{
    private static Color panelColor =
        new Color(0.05f, 0.05f, 0.05f, 0.85f);

    private static Color buttonColor =
        new Color(0.15f, 0.15f, 0.15f, 0.90f);

    private static Color orange =
        new Color(1f, 0.48f, 0f, 1f);

    private static string[] weaponNames =
    {
        "Knife",
        "Pistol",
        "Shotgun",
        "MP5",
        "AK47",
        "M4",
        "Sniper",
        "Bow",
        "Katana"
    };

    // ==========================================
    // GENERATE GAMEPLAY HUD
    // ==========================================

    [MenuItem("Dark Tools/HUD Modernization/Generate Gameplay HUD")]
    public static void GenerateHUD()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "Exit Play Mode before generating the HUD.",
                "OK"
            );

            return;
        }

        GameObject canvasObject = GameObject.Find("Canvas");

        if (canvasObject == null ||
            canvasObject.GetComponent<Canvas>() == null)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "Gameplay Canvas was not found.",
                "OK"
            );

            return;
        }

        Transform existing =
            canvasObject.transform.Find("Dark Modern HUD");

        if (existing != null)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "The modern HUD already exists. No changes made.",
                "OK"
            );

            return;
        }

        GameObject root = CreateUI(
            "Dark Modern HUD",
            canvasObject.transform
        );

        RectTransform rootRect =
            root.GetComponent<RectTransform>();

        rootRect.anchorMin = Vector2.zero;
        rootRect.anchorMax = Vector2.one;
        rootRect.offsetMin = Vector2.zero;
        rootRect.offsetMax = Vector2.zero;

        Undo.RegisterCreatedObjectUndo(
            root,
            "Generate Dark HUD"
        );

        DarkHUDController controller =
            root.AddComponent<DarkHUDController>();

        controller.weaponButtons = new Button[9];
        controller.weaponHighlights = new Image[9];
        controller.weaponIcons = new Sprite[9];

        // ==========================================
        // SELECTED WEAPON DISPLAY
        // ==========================================

        GameObject weaponDisplay = CreatePanel(
            "Selected Weapon Display",
            root.transform,
            new Vector2(1f, 1f),
            new Vector2(-110f, -40f),
            new Vector2(190f, 65f),
            panelColor
        );

        controller.weaponNameText = CreateText(
            "Weapon Name",
            weaponDisplay.transform,
            "WEAPON",
            19,
            new Vector2(25f, 15f),
            new Vector2(130f, 25f)
        );

        controller.ammoText = CreateText(
            "Ammo Counter",
            weaponDisplay.transform,
            "-- / --",
            21,
            new Vector2(25f, -15f),
            new Vector2(130f, 28f)
        );

        GameObject icon = CreateUI(
            "Selected Weapon Icon",
            weaponDisplay.transform
        );

        SetRect(
            icon,
            new Vector2(0.5f, 0.5f),
            new Vector2(-65f, 0f),
            new Vector2(45f, 45f)
        );

        controller.selectedWeaponIcon =
            icon.AddComponent<Image>();

        controller.selectedWeaponIcon.preserveAspect = true;
        controller.selectedWeaponIcon.raycastTarget = false;
        controller.selectedWeaponIcon.enabled = false;

        // ==========================================
        // INVENTORY TOGGLE BUTTON
        // ==========================================

        Button inventoryButton = CreateButton(
            "Inventory Toggle",
            root.transform,
            "BAG",
            new Vector2(1f, 1f),
            new Vector2(-245f, -40f),
            new Vector2(58f, 58f)
        );

        UnityEventTools.AddPersistentListener(
            inventoryButton.onClick,
            controller.ToggleInventory
        );

        // ==========================================
        // BOTTOM INVENTORY DRAWER
        // ==========================================

        GameObject inventory = CreatePanel(
            "Weapon Inventory",
            root.transform,
            new Vector2(0.5f, 0f),
            new Vector2(0f, 62f),
            new Vector2(720f, 112f),
            panelColor
        );

        inventory.GetComponent<Image>().raycastTarget = true;

        controller.inventoryPanel = inventory;

        Text inventoryTitle = CreateText(
            "Inventory Title",
            inventory.transform,
            "WEAPON INVENTORY",
            15,
            new Vector2(0f, 40f),
            new Vector2(400f, 22f)
        );

        inventoryTitle.color = orange;

        // ==========================================
        // GENERATE ALL NINE WEAPON SLOTS
        // ==========================================

        for (int i = 0; i < 9; i++)
        {
            float x = -320f + (i * 80f);

            Button slot = CreateButton(
                "Weapon " + (i + 1) +
                " - " + weaponNames[i],
                inventory.transform,
                weaponNames[i],
                new Vector2(0.5f, 0.5f),
                new Vector2(x, -13f),
                new Vector2(74f, 66f)
            );

            controller.weaponButtons[i] = slot;

            controller.weaponHighlights[i] =
                slot.GetComponent<Image>();
        }

        // ==========================================
        // CLOSE INVENTORY BUTTON
        // ==========================================

        Button closeButton = CreateButton(
            "Close Inventory",
            inventory.transform,
            "X",
            new Vector2(1f, 1f),
            new Vector2(-15f, -15f),
            new Vector2(24f, 24f)
        );

        UnityEventTools.AddPersistentListener(
            closeButton.onClick,
            controller.CloseInventory
        );

        // Inventory starts hidden.

        inventory.SetActive(false);

        EditorUtility.SetDirty(controller);

        EditorSceneManager.MarkSceneDirty(
            canvasObject.scene
        );

        Selection.activeGameObject = root;

        Debug.Log(
            "DARK HUD: Gameplay inventory generated successfully."
        );

        EditorUtility.DisplayDialog(
            "Dark HUD",
            "Gameplay HUD generated successfully.\n\n" +
            "9 weapon slots created.\n" +
            "Inventory toggle connected.\n" +
            "Weapon and ammo display created.\n\n" +
            "Existing mobile controls preserved.",
            "OK"
        );
    }

    // ==========================================
    // CLEAN LEGACY HUD
    // ==========================================

    [MenuItem("Dark Tools/HUD Modernization/Clean Legacy HUD")]
    public static void CleanLegacyHUD()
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

        GameObject canvasObject = GameObject.Find("Canvas");

        if (canvasObject == null ||
            canvasObject.transform.Find("Dark Modern HUD") == null)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "The new HUD was not found. No changes made.",
                "OK"
            );

            return;
        }

        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig == null)
        {
            Debug.LogWarning(
                "Mobile control rig not found."
            );

            return;
        }

        Transform panel = rig.transform.Find(
            "CF2-Canvas/CF2-Panel"
        );

        if (panel == null)
        {
            Debug.LogWarning(
                "CF2-Panel not found."
            );

            return;
        }

        string[] legacyObjects =
        {
            "Psitol",
            "M4",
            "Shoot Gun",
            "Pistol Text",
            "M4 Text",
            "ShootGun Text"
        };

        int count = 0;

        foreach (string objectName in legacyObjects)
        {
            Transform item = panel.Find(objectName);

            if (item != null &&
                item.gameObject.activeSelf)
            {
                Undo.RecordObject(
                    item.gameObject,
                    "Hide Legacy HUD"
                );

                item.gameObject.SetActive(false);

                EditorUtility.SetDirty(
                    item.gameObject
                );

                count++;

                Debug.Log(
                    "DARK HUD: Disabled " + objectName
                );
            }
        }

        EditorSceneManager.MarkSceneDirty(rig.scene);

        Debug.Log(
            "DARK HUD: " + count +
            " legacy HUD objects disabled."
        );

        EditorUtility.DisplayDialog(
            "Dark HUD Cleanup",
            count + " old HUD objects disabled.\n\n" +
            "Old weapon buttons hidden.\n" +
            "Old ammunition counters hidden.\n\n" +
            "Existing movement and action controls preserved.",
            "OK"
        );
    }

    // ==========================================
    // RESTORE LEGACY HUD IF REQUIRED
    // ==========================================

    [MenuItem("Dark Tools/HUD Modernization/Restore Legacy HUD")]
    public static void RestoreLegacyHUD()
    {
        if (EditorApplication.isPlaying)
            return;

        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig == null)
            return;

        Transform panel = rig.transform.Find(
            "CF2-Canvas/CF2-Panel"
        );

        if (panel == null)
            return;

        string[] legacyObjects =
        {
            "Psitol",
            "M4",
            "Shoot Gun",
            "Pistol Text",
            "M4 Text",
            "ShootGun Text"
        };

        int count = 0;

        foreach (string objectName in legacyObjects)
        {
            Transform item = panel.Find(objectName);

            if (item != null &&
                !item.gameObject.activeSelf)
            {
                Undo.RecordObject(
                    item.gameObject,
                    "Restore Legacy HUD"
                );

                item.gameObject.SetActive(true);

                EditorUtility.SetDirty(
                    item.gameObject
                );

                count++;
            }
        }

        EditorSceneManager.MarkSceneDirty(rig.scene);

        EditorUtility.DisplayDialog(
            "Dark HUD",
            count + " legacy HUD objects enabled.",
            "OK"
        );
    }

    // ==========================================
    // CREATE UI OBJECT
    // ==========================================

    private static GameObject CreateUI(
        string objectName,
        Transform parent)
    {
        GameObject obj = new GameObject(
            objectName,
            typeof(RectTransform)
        );

        obj.transform.SetParent(parent, false);

        return obj;
    }

    // ==========================================
    // CONFIGURE RECT TRANSFORM
    // ==========================================

    private static void SetRect(
        GameObject obj,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    // ==========================================
    // CREATE PANEL
    // ==========================================

    private static GameObject CreatePanel(
        string objectName,
        Transform parent,
        Vector2 anchor,
        Vector2 position,
        Vector2 size,
        Color color)
    {
        GameObject obj = CreateUI(
            objectName,
            parent
        );

        SetRect(
            obj,
            anchor,
            position,
            size
        );

        Image image = obj.AddComponent<Image>();

        image.color = color;
        image.raycastTarget = false;

        return obj;
    }

    // ==========================================
    // CREATE TEXT
    // ==========================================

    private static Text CreateText(
        string objectName,
        Transform parent,
        string content,
        int fontSize,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj = CreateUI(
            objectName,
            parent
        );

        SetRect(
            obj,
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Text text = obj.AddComponent<Text>();

        text.font = Resources.GetBuiltinResource<Font>(
            "Arial.ttf"
        );

        text.text = content;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.fontStyle = FontStyle.Bold;
        text.raycastTarget = false;

        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = 9;
        text.resizeTextMaxSize = fontSize;

        return text;
    }

    // ==========================================
    // CREATE BUTTON
    // ==========================================

    private static Button CreateButton(
        string objectName,
        Transform parent,
        string label,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj = CreatePanel(
            objectName,
            parent,
            anchor,
            position,
            size,
            buttonColor
        );

        Image image = obj.GetComponent<Image>();

        image.raycastTarget = true;

        Button button = obj.AddComponent<Button>();

        button.targetGraphic = image;

        button.transition =
            Selectable.Transition.None;

        CreateText(
            "Label",
            obj.transform,
            label,
            15,
            Vector2.zero,
            size - new Vector2(6f, 6f)
        );

        return button;
    }
}