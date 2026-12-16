using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;

public class DarkWeaponIconGenerator : EditorWindow
{
    private const string IconFolder = "Assets/DarkHUDIcons";

    private string[] weaponNames =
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

    private GameObject[] weaponModels = new GameObject[9];

    private Vector3[] weaponRotations = new Vector3[9];

    private Vector2 scrollPosition;

    private int previewIndex = 0;

    private Texture2D previewTexture;

    private float brightness = 1.15f;

    private float padding = 1.15f;

    private const int IconWidth = 512;
    private const int IconHeight = 256;

    [MenuItem("Dark Tools/HUD Modernization/Weapon Icon Generator")]
    public static void OpenWindow()
    {
        DarkWeaponIconGenerator window =
            GetWindow<DarkWeaponIconGenerator>();

        window.titleContent =
            new GUIContent("Weapon Icons");

        window.minSize = new Vector2(600, 650);

        window.Show();
    }

    private void OnGUI()
    {
        EditorGUILayout.Space();

        GUILayout.Label(
            "DARK — Tactical Weapon Icons",
            EditorStyles.boldLabel
        );

        EditorGUILayout.HelpBox(
            "Assign the actual weapon models, preview their " +
            "appearance and generate transparent inventory icons. " +
            "Original weapon assets will not be modified.",
            MessageType.Info
        );

        EditorGUILayout.Space();

        if (GUILayout.Button(
            "Automatically Find Weapon Models",
            GUILayout.Height(32)))
        {
            FindWeaponModels();
        }

        EditorGUILayout.Space();

        scrollPosition =
            EditorGUILayout.BeginScrollView(scrollPosition);

        for (int i = 0; i < weaponNames.Length; i++)
        {
            EditorGUILayout.BeginVertical("box");

            GUILayout.Label(
                weaponNames[i],
                EditorStyles.boldLabel
            );

            weaponModels[i] =
                (GameObject)EditorGUILayout.ObjectField(
                    "Weapon Model",
                    weaponModels[i],
                    typeof(GameObject),
                    true
                );

            weaponRotations[i] =
                EditorGUILayout.Vector3Field(
                    "Rotation",
                    weaponRotations[i]
                );

            if (GUILayout.Button(
                "Preview " + weaponNames[i]))
            {
                previewIndex = i;
                UpdatePreview();
            }

            EditorGUILayout.EndVertical();
        }

        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();

        brightness = EditorGUILayout.Slider(
            "Lighting",
            brightness,
            0.5f,
            2f
        );

        padding = EditorGUILayout.Slider(
            "Icon Padding",
            padding,
            1.02f,
            1.6f
        );

        EditorGUILayout.Space();

        GUILayout.Label(
            "Preview: " + weaponNames[previewIndex],
            EditorStyles.boldLabel
        );

        if (previewTexture != null)
        {
            Rect previewRect =
                GUILayoutUtility.GetRect(
                    400,
                    180,
                    GUILayout.ExpandWidth(true)
                );

            EditorGUI.DrawRect(
                previewRect,
                new Color(0.08f, 0.08f, 0.08f)
            );

            GUI.DrawTexture(
                previewRect,
                previewTexture,
                ScaleMode.ScaleToFit,
                true
            );
        }

        if (GUILayout.Button("Refresh Preview"))
        {
            UpdatePreview();
        }

        EditorGUILayout.Space();

        GUI.backgroundColor =
            new Color(1f, 0.65f, 0.25f);

        if (GUILayout.Button(
            "GENERATE WEAPON ICONS",
            GUILayout.Height(38)))
        {
            GenerateAllIcons();
        }

        GUI.backgroundColor = Color.white;

        if (GUILayout.Button(
            "Apply Icons and Improve HUD Layout",
            GUILayout.Height(32)))
        {
            ApplyIconsAndLayout();
        }
    }

    // ==========================================
    // AUTOMATIC MODEL DISCOVERY
    // ==========================================

    private void FindWeaponModels()
    {
        string[] prefabGuids =
            AssetDatabase.FindAssets("t:Prefab");

        string[] modelGuids =
            AssetDatabase.FindAssets("t:Model");

        List<string> allGuids = new List<string>();

        allGuids.AddRange(prefabGuids);
        allGuids.AddRange(modelGuids);

        for (int i = 0; i < weaponNames.Length; i++)
        {
            string targetName =
                weaponNames[i].ToLowerInvariant();

            int bestScore = -1;

            GameObject bestModel = null;

            foreach (string guid in allGuids)
            {
                string path =
                    AssetDatabase.GUIDToAssetPath(guid);

                string filename =
                    Path.GetFileNameWithoutExtension(path)
                    .ToLowerInvariant();

                string normalizedFilename =
                    NormalizeName(filename);

                string normalizedTarget =
                    NormalizeName(targetName);

                int score = -1;

                if (normalizedFilename == normalizedTarget)
                {
                    score = 100;
                }
                else if (
                    normalizedFilename.Contains(
                        normalizedTarget))
                {
                    score = 50;
                }

                if (score < 0)
                    continue;

                if (filename.Contains("pickup"))
                    score -= 10;

                if (filename.Contains("player"))
                    score -= 10;

                if (filename.Contains("icon"))
                    score -= 30;

                if (filename.Contains("ammo"))
                    score -= 40;

                GameObject model =
                    AssetDatabase.LoadAssetAtPath<GameObject>(
                        path
                    );

                if (model == null)
                    continue;

                Renderer[] renderers =
                    model.GetComponentsInChildren<Renderer>(
                        true
                    );

                if (renderers.Length == 0)
                    continue;

                if (score > bestScore)
                {
                    bestScore = score;
                    bestModel = model;
                }
            }

            if (bestModel != null)
            {
                weaponModels[i] = bestModel;

                Debug.Log(
                    "Weapon candidate: " +
                    weaponNames[i] +
                    " = " +
                    AssetDatabase.GetAssetPath(bestModel)
                );
            }
        }

        EditorUtility.DisplayDialog(
            "Weapon Models",
            "Automatic search completed.\n\n" +
            "Check the assigned models before generating icons.",
            "OK"
        );
    }

    private string NormalizeName(string value)
    {
        return value
            .Replace(" ", "")
            .Replace("_", "")
            .Replace("-", "")
            .ToLowerInvariant();
    }

    // ==========================================
    // PREVIEW GENERATION
    // ==========================================

    private void UpdatePreview()
    {
        if (weaponModels[previewIndex] == null)
        {
            EditorUtility.DisplayDialog(
                "Missing Weapon",
                "Assign a weapon model first.",
                "OK"
            );

            return;
        }

        if (previewTexture != null)
        {
            DestroyImmediate(previewTexture);
        }

        previewTexture = RenderWeapon(
            weaponModels[previewIndex],
            weaponRotations[previewIndex]
        );

        Repaint();
    }

    // ==========================================
    // RENDER WEAPON WITH TRANSPARENT BACKGROUND
    // ==========================================

    private Texture2D RenderWeapon(
        GameObject source,
        Vector3 rotation)
    {
        PreviewRenderUtility preview = null;

        GameObject model = null;

        Texture2D output = null;

        RenderTexture previousRT =
            RenderTexture.active;

        try
        {
            preview = new PreviewRenderUtility();

            model =
                Instantiate(source) as GameObject;

            model.hideFlags = HideFlags.HideAndDontSave;

            model.transform.position = Vector3.zero;

            model.transform.rotation =
                Quaternion.Euler(rotation);

            model.SetActive(true);

            // Disable gameplay scripts on the preview copy.

            MonoBehaviour[] scripts =
                model.GetComponentsInChildren<MonoBehaviour>(
                    true
                );

            foreach (MonoBehaviour script in scripts)
            {
                script.enabled = false;
            }

            Animator[] animators =
                model.GetComponentsInChildren<Animator>(
                    true
                );

            foreach (Animator animator in animators)
            {
                animator.enabled = false;
            }

            // Disable non-weapon visual elements where possible.

            ParticleSystem[] particles =
                model.GetComponentsInChildren<ParticleSystem>(
                    true
                );

            foreach (ParticleSystem particle in particles)
            {
                particle.gameObject.SetActive(false);
            }

            Camera[] cameras =
                model.GetComponentsInChildren<Camera>(
                    true
                );

            foreach (Camera camera in cameras)
            {
                camera.enabled = false;
            }

            Light[] modelLights =
                model.GetComponentsInChildren<Light>(
                    true
                );

            foreach (Light light in modelLights)
            {
                light.enabled = false;
            }

            Bounds bounds;

            if (!CalculateBounds(model, out bounds))
            {
                Debug.LogWarning(
                    "No visible mesh found in " + source.name
                );

                return null;
            }

            model.transform.position -= bounds.center;

            CalculateBounds(model, out bounds);

            preview.AddSingleGO(model);

            Camera previewCamera = preview.camera;

            previewCamera.clearFlags =
                CameraClearFlags.SolidColor;

            previewCamera.backgroundColor = Color.clear;

            previewCamera.orthographic = true;

            previewCamera.aspect =
                (float)IconWidth / IconHeight;

            float verticalSize =
                bounds.extents.y;

            float horizontalSize =
                bounds.extents.x /
                previewCamera.aspect;

            float cameraSize =
                Mathf.Max(verticalSize, horizontalSize);

            previewCamera.orthographicSize =
                Mathf.Max(cameraSize * padding, 0.01f);

            float distance =
                Mathf.Max(bounds.size.magnitude * 2f, 1f);

            previewCamera.transform.position =
                new Vector3(
                    0f,
                    0f,
                    -distance
                );

            previewCamera.transform.rotation =
                Quaternion.identity;

            previewCamera.nearClipPlane = 0.001f;

            previewCamera.farClipPlane =
                distance * 4f + 10f;

            preview.lights[0].intensity =
                brightness;

            preview.lights[0].transform.rotation =
                Quaternion.Euler(35f, 35f, 0f);

            preview.lights[1].intensity =
                brightness * 0.6f;

            preview.lights[1].transform.rotation =
                Quaternion.Euler(
                    340f,
                    210f,
                    0f
                );

            preview.ambientColor =
                new Color(0.45f, 0.45f, 0.45f);

            Rect rect =
                new Rect(
                    0,
                    0,
                    IconWidth,
                    IconHeight
                );

            preview.BeginPreview(rect, GUIStyle.none);

            previewCamera.Render();

            Texture renderedTexture =
                preview.EndPreview();

            RenderTexture temporary =
                RenderTexture.GetTemporary(
                    IconWidth,
                    IconHeight,
                    0,
                    RenderTextureFormat.ARGB32
                );

            Graphics.Blit(
                renderedTexture,
                temporary
            );

            RenderTexture.active = temporary;

            output = new Texture2D(
                IconWidth,
                IconHeight,
                TextureFormat.RGBA32,
                false
            );

            output.ReadPixels(rect, 0, 0);

            output.Apply();

            RenderTexture.active = previousRT;

            RenderTexture.ReleaseTemporary(temporary);

            return output;
        }
        catch (System.Exception exception)
        {
            Debug.LogError(
                "Weapon rendering failed: " +
                exception.Message
            );

            return null;
        }
        finally
        {
            RenderTexture.active = previousRT;

            if (preview != null)
            {
                preview.Cleanup();
            }

            if (model != null)
            {
                DestroyImmediate(model);
            }
        }
    }

    private bool CalculateBounds(
        GameObject model,
        out Bounds result)
    {
        result = new Bounds();

        bool initialized = false;

        Renderer[] renderers =
            model.GetComponentsInChildren<Renderer>(
                true
            );

        foreach (Renderer renderer in renderers)
        {
            if (!renderer.enabled)
                continue;

            if (!renderer.gameObject.activeInHierarchy)
                continue;

            if (!(renderer is MeshRenderer) &&
                !(renderer is SkinnedMeshRenderer))
            {
                continue;
            }

            if (!initialized)
            {
                result = renderer.bounds;
                initialized = true;
            }
            else
            {
                result.Encapsulate(renderer.bounds);
            }
        }

        return initialized;
    }

    // ==========================================
    // GENERATE AND SAVE ICONS
    // ==========================================

    private void GenerateAllIcons()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog(
                "Dark HUD",
                "Exit Play Mode before generating icons.",
                "OK"
            );

            return;
        }

        if (!AssetDatabase.IsValidFolder(IconFolder))
        {
            AssetDatabase.CreateFolder(
                "Assets",
                "DarkHUDIcons"
            );
        }

        int generated = 0;

        List<string> missing = new List<string>();

        try
        {
            for (int i = 0; i < weaponNames.Length; i++)
            {
                EditorUtility.DisplayProgressBar(
                    "Generating Weapon Icons",
                    weaponNames[i],
                    (float)i / weaponNames.Length
                );

                if (weaponModels[i] == null)
                {
                    missing.Add(weaponNames[i]);
                    continue;
                }

                Texture2D icon = RenderWeapon(
                    weaponModels[i],
                    weaponRotations[i]
                );

                if (icon == null)
                {
                    missing.Add(weaponNames[i]);
                    continue;
                }

                string path =
                    IconFolder + "/" +
                    weaponNames[i] + ".png";

                // Replace PNG only.
                // Existing .meta files remain unchanged.

                File.WriteAllBytes(
                    path,
                    icon.EncodeToPNG()
                );

                DestroyImmediate(icon);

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

                    importer.alphaIsTransparency = true;

                    importer.mipmapEnabled = false;

                    importer.filterMode =
                        FilterMode.Bilinear;

                    importer.textureCompression =
                        TextureImporterCompression.Uncompressed;

                    importer.SaveAndReimport();
                }

                generated++;
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        AssetDatabase.Refresh();
        AssetDatabase.SaveAssets();

        string message =
            generated + " weapon icons generated.";

        if (missing.Count > 0)
        {
            message +=
                "\n\nNot generated:\n" +
                string.Join(", ", missing.ToArray());
        }

        EditorUtility.DisplayDialog(
            "Weapon Icons",
            message,
            "OK"
        );
    }

    // ==========================================
    // APPLY ICONS AND HUD LAYOUT
    // ==========================================

    private void ApplyIconsAndLayout()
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
            Debug.LogWarning("Canvas not found.");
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
            "Improve Weapon HUD"
        );

        controller.weaponIcons = new Sprite[9];

        Transform inventory =
            root.Find("Weapon Inventory");

        for (int i = 0; i < weaponNames.Length; i++)
        {
            string path =
                IconFolder + "/" +
                weaponNames[i] + ".png";

            Sprite sprite =
                AssetDatabase.LoadAssetAtPath<Sprite>(
                    path
                );

            controller.weaponIcons[i] = sprite;

            if (inventory == null)
                continue;

            Transform slot =
                inventory.Find(
                    "Weapon " + (i + 1) +
                    " - " + weaponNames[i]
                );

            if (slot == null)
                continue;

            Transform icon =
                slot.Find("Weapon Icon");

            if (icon != null)
            {
                Image image =
                    icon.GetComponent<Image>();

                if (image != null)
                {
                    image.sprite = sprite;

                    image.preserveAspect = true;

                    image.color = Color.white;

                    image.raycastTarget = false;
                }

                SetRect(
                    icon,
                    new Vector2(0.5f, 0.5f),
                    new Vector2(0f, 6f),
                    new Vector2(49f, 30f)
                );
            }
        }

        // Increase separation from the combat controls.

        SetRect(
            inventory,
            new Vector2(0.5f, 0f),
            new Vector2(-15f, 65f),
            new Vector2(540f, 86f)
        );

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
                // Grenade moved higher on the right.

                SetRect(
                    panel.Find("Button-Grenade"),
                    new Vector2(1f, 0f),
                    new Vector2(-110f, 285f),
                    new Vector2(55f, 55f)
                );

                // Reload positioned above the fire area.

                SetRect(
                    panel.Find("Button-Reload"),
                    new Vector2(1f, 0f),
                    new Vector2(-190f, 235f),
                    new Vector2(55f, 55f)
                );
            }
        }

        EditorUtility.SetDirty(controller);

        EditorSceneManager.MarkSceneDirty(
            canvas.scene
        );

        EditorUtility.DisplayDialog(
            "Dark HUD",
            "Weapon icons assigned.\n\n" +
            "Grenade button moved upward.\n" +
            "Reload button repositioned.\n\n" +
            "Save the scene and test the layout.",
            "OK"
        );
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

        EditorUtility.SetDirty(rect);
    }

    private void OnDestroy()
    {
        if (previewTexture != null)
        {
            DestroyImmediate(previewTexture);
        }
    }
}