using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Collections.Generic;

// Scene-only visual update. No player, weapon or input scripts are changed.
public static class DarkTacticalHUDUpgrade
{
    private const string IconFolder = "Assets/DarkHUDIcons/";
    private static readonly Color Dark = new Color(0.045f, 0.05f, 0.055f, 0.98f);
    private static readonly Color Orange = new Color(1f, 0.48f, 0.025f, 1f);
    private static readonly Color Border = new Color(0.55f, 0.57f, 0.60f, 0.8f);
    private static readonly string[] Weapons = {
        "Knife", "Pistol", "Shotgun", "MP5", "AK47", "M4", "Sniper", "Bow", "Katana"
    };
    private static readonly string[] Controls = {
        "Run", "Use", "Reload", "Jump", "Fire", "Crouch", "Zoom", "Grenade"
    };

    [MenuItem("Dark Tools/HUD Modernization/Apply Tactical HUD Design")]
    public static void Apply()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            EditorUtility.DisplayDialog("Tactical HUD", "Exit Play Mode first.", "OK");
            return;
        }
        GameObject canvas = GameObject.Find("Canvas");
        Transform root = canvas == null ? null : canvas.transform.Find("Dark Modern HUD");
        DarkHUDController controller = root == null ? null : root.GetComponent<DarkHUDController>();
        if (controller == null)
        {
            EditorUtility.DisplayDialog("Tactical HUD", "Open Game Play.unity with the existing Dark Modern HUD first.", "OK");
            return;
        }
        Transform inventory = root.Find("Weapon Inventory");
        if (inventory == null)
        {
            EditorUtility.DisplayDialog("Tactical HUD", "Existing Weapon Inventory not found. No changes made.", "OK");
            return;
        }

        // Check all necessary files before touching the scene.
        AssetDatabase.Refresh();
        Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        List<string> missing = new List<string>();
        foreach (string name in Weapons) LoadSprite(name, sprites, missing);
        LoadSprite("Backpack", sprites, missing);
        foreach (string name in Controls) LoadSprite(name + "Button", sprites, missing);
        if (missing.Count != 0)
        {
            EditorUtility.DisplayDialog("Tactical HUD", "Missing sprite files:\n" + string.Join("\n", missing.ToArray()) + "\n\nCopy the complete Assets folder from the package and try again.", "OK");
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(canvas, "Apply Tactical HUD Design");
        controller.weaponIcons = new Sprite[Weapons.Length];
        List<string> skipped = new List<string>();
        int slots = 0;
        for (int i = 0; i < Weapons.Length; i++)
        {
            Sprite sprite = sprites[Weapons[i]];
            controller.weaponIcons[i] = sprite;
            Transform slot = inventory.Find("Weapon " + (i + 1) + " - " + Weapons[i]);
            if (slot == null)
            {
                skipped.Add("Inventory slot: " + Weapons[i]);
                continue;
            }
            // The existing controller continues to colour the original slot image.
            // An opaque inset makes that changing colour visible as a border only.
            Image original = slot.GetComponent<Image>();
            if (original != null)
            {
                SetOutline(original, Border, 0.65f);
                Image fill = GetOrCreateImage(slot, "Tactical Card Interior");
                fill.transform.SetAsFirstSibling();
                RectTransform fr = fill.rectTransform;
                fr.anchorMin = Vector2.zero;
                fr.anchorMax = Vector2.one;
                fr.offsetMin = new Vector2(2f, 2f);
                fr.offsetMax = new Vector2(-2f, -2f);
                fr.localScale = Vector3.one;
                fill.sprite = null;
                fill.color = Dark;
                fill.raycastTarget = false;
            }
            else skipped.Add("Border: " + Weapons[i]);

            Image icon = GetOrCreateImage(slot, "Weapon Icon");
            icon.sprite = sprite;
            icon.color = Color.white;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            SetRect(icon.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, 6f), new Vector2(49f, 31f));
            icon.transform.SetAsLastSibling();
            Transform label = slot.Find("Label");
            if (label != null)
            {
                label.SetAsLastSibling();
                SetRect(label, new Vector2(0.5f, 0.5f), new Vector2(0f, -17f), new Vector2(51f, 14f));
                Text text = label.GetComponent<Text>();
                if (text != null) { text.color = Color.white; text.fontStyle = FontStyle.Bold; text.raycastTarget = false; }
            }
            slots++;
        }
        SetRect(inventory, new Vector2(0.5f, 0f), new Vector2(-15f, 49f), new Vector2(540f, 86f));
        SetBackground(inventory, new Color(0.035f, 0.04f, 0.045f, 0.88f));
        inventory.gameObject.SetActive(false);

        Transform bag = root.Find("Inventory Toggle");
        if (bag != null)
        {
            Transform label = bag.Find("Label");
            if (label != null) label.gameObject.SetActive(false);
            Image icon = GetOrCreateImage(bag, "Backpack Icon");
            icon.sprite = sprites["Backpack"];
            icon.color = Color.white;
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            SetRect(icon.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(35f, 35f));
            SetBackground(bag, Dark);
            SetOutline(bag.GetComponent<Image>(), Orange, 1.3f);
        }
        else skipped.Add("Backpack button");

        Transform display = root.Find("Selected Weapon Display");
        if (display != null)
        {
            SetBackground(display, Dark);
            SetOutline(display.GetComponent<Image>(), Orange, 1.3f);
            Transform icon = display.Find("Selected Weapon Icon");
            if (icon != null)
            {
                Image image = icon.GetComponent<Image>();
                if (image != null) { image.preserveAspect = true; image.raycastTarget = false; }
                SetRect(icon, new Vector2(0.5f, 0.5f), new Vector2(-52f, 0f), new Vector2(48f, 36f));
            }
        }
        SetBackground(root.Find("Mission Banner"), new Color(0.035f, 0.04f, 0.045f, 0.85f));

        int reskinned = 0;
        int animatorRefs = 0;
        GameObject rig = GameObject.Find("CF2-Realistic-FPS-Prefab-Rig");
        Transform panel = rig == null ? null : rig.transform.Find("CF2-Canvas/CF2-Panel");
        if (panel == null) skipped.Add("Control Freak 2 panel");
        else
        {
            Undo.RegisterFullObjectHierarchyUndo(rig, "Apply Tactical Controls");
            for (int i = 0; i < Controls.Length; i++)
            {
                string name = Controls[i];
                Transform control = FindControl(panel, name);
                if (control == null) { skipped.Add(name + " control"); continue; }
                // No changes to button input components, bindings, or callbacks.
                int references;
                if (Reskin(control, sprites[name + "Button"], out references))
                {
                    reskinned++;
                    animatorRefs += references;
                    if (references == 0) Debug.LogWarning("DARK: " + name + " image replaced, but no existing animator sprite references found. Verify its Play Mode appearance.");
                }
                else skipped.Add(name + " control visual");

                if (name == "Grenade")
                    SetRect(control, new Vector2(1f, 1f), new Vector2(-46f, -110f), new Vector2(60f, 60f));
                else if (name == "Reload")
                    SetRect(control, new Vector2(1f, 0f), new Vector2(-140f, 235f), new Vector2(60f, 60f));
            }
            EditorSceneManager.MarkSceneDirty(rig.scene);
        }
        EditorUtility.SetDirty(controller);
        EditorSceneManager.MarkSceneDirty(canvas.scene);
        AssetDatabase.SaveAssets();
        string result = slots + "/9 inventory slots updated.\n" + reskinned + "/8 control graphics updated.\n" + animatorRefs + " existing animator sprite references updated.\n\nSave the scene and test input and layout in Play Mode.";
        if (skipped.Count > 0) result += "\n\nNot found / skipped:\n" + string.Join("\n", skipped.ToArray());
        Debug.Log("DARK Tactical HUD: " + result);
        EditorUtility.DisplayDialog("Tactical HUD", result, "OK");
    }

    private static void LoadSprite(string name, Dictionary<string, Sprite> sprites, List<string> missing)
    {
        string path = IconFolder + name + ".png";
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
        if (importer == null) { missing.Add(path); return; }
        bool change = importer.textureType != TextureImporterType.Sprite || importer.spriteImportMode != SpriteImportMode.Single || !importer.alphaIsTransparency || importer.mipmapEnabled || importer.textureCompression != TextureImporterCompression.Uncompressed || importer.filterMode != FilterMode.Bilinear || importer.maxTextureSize < 512;
        if (change)
        {
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.filterMode = FilterMode.Bilinear;
            importer.maxTextureSize = Mathf.Max(512, importer.maxTextureSize);
            importer.SaveAndReimport();
        }
        Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        if (sprite == null) missing.Add(path); else sprites[name] = sprite;
    }

    private static Transform FindControl(Transform panel, string name)
    {
        // First use exact known names. Fall back only to narrowly defined aliases.
        Transform direct = panel.Find("Button-" + name);
        if (direct != null) return direct;
        string key = name.ToLowerInvariant();
        RectTransform[] items = panel.GetComponentsInChildren<RectTransform>(true);
        foreach (RectTransform item in items)
        {
            string n = item.name.ToLowerInvariant().Replace("-", "").Replace("_", "").Replace(" ", "");
            if (n == "button" + key || n == key + "button" || n == key) return item;
            if (key == "grenade" && (n == "buttonthrowgrenade" || n == "buttonthrow")) return item;
            if (key == "run" && (n == "buttonsprint" || n == "sprintbutton")) return item;
            if (key == "zoom" && (n == "buttonaim" || n == "aimbutton")) return item;
        }
        return null;
    }

    private static bool Reskin(Transform control, Sprite sprite, out int changed)
    {
        changed = 0;
        Image visual = null;
        Image[] images = control.GetComponentsInChildren<Image>(true);
        foreach (Image image in images)
        {
            if (image.name.ToLowerInvariant().Contains("sprite")) { visual = image; break; }
        }
        // Only fall back when there is a single unambiguous image.
        if (visual == null && images.Length == 1) visual = images[0];
        if (visual == null) return false;

        // CF2 can restore its configured neutral/pressed sprites at runtime.
        // Replace only existing Sprite references on scene sprite-animator components.
        MonoBehaviour[] components = control.GetComponentsInChildren<MonoBehaviour>(true);
        foreach (MonoBehaviour component in components)
        {
            if (component == null) continue;
            string type = component.GetType().Name.ToLowerInvariant();
            if (!type.Contains("spriteanimator") && !type.Contains("buttonsprite")) continue;
            SerializedObject serialized = new SerializedObject(component);
            SerializedProperty property = serialized.GetIterator();
            bool dirty = false;
            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.ObjectReference) continue;
                if (!(property.objectReferenceValue is Sprite)) continue;
                if (property.objectReferenceValue == sprite) continue;
                property.objectReferenceValue = sprite;
                dirty = true;
                changed++;
            }
            if (dirty) serialized.ApplyModifiedProperties();
        }
        visual.sprite = sprite;
        visual.overrideSprite = null;
        visual.type = Image.Type.Simple;
        visual.preserveAspect = true;
        visual.color = Color.white;
        EditorUtility.SetDirty(visual);
        return true;
    }

    private static Image GetOrCreateImage(Transform parent, string name)
    {
        Transform existing = parent.Find(name);
        GameObject go;
        if (existing == null)
        {
            go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            Undo.RegisterCreatedObjectUndo(go, "Create Tactical Graphic");
        }
        else go = existing.gameObject;
        Image image = go.GetComponent<Image>();
        if (image == null) image = Undo.AddComponent<Image>(go);
        image.raycastTarget = false;
        return image;
    }

    private static void SetOutline(Image image, Color color, float width)
    {
        if (image == null) return;
        Outline outline = image.GetComponent<Outline>();
        if (outline == null) outline = Undo.AddComponent<Outline>(image.gameObject);
        outline.effectColor = color;
        outline.effectDistance = new Vector2(width, -width);
        outline.useGraphicAlpha = false;
    }

    private static void SetBackground(Transform item, Color color)
    {
        if (item == null) return;
        Image image = item.GetComponent<Image>();
        if (image != null) image.color = color;
    }

    private static void SetRect(Transform item, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        if (item == null) return;
        RectTransform rect = item.GetComponent<RectTransform>();
        if (rect == null) return;
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
        EditorUtility.SetDirty(rect);
    }
}
