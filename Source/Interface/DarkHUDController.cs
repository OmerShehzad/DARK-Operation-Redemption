using UnityEngine;
using UnityEngine.UI;

public class DarkHUDController : MonoBehaviour
{
    [Header("Inventory")]
    public GameObject inventoryPanel;
    public Button[] weaponButtons = new Button[9];
    public Image[] weaponHighlights = new Image[9];
    public Sprite[] weaponIcons = new Sprite[9];

    [Header("Selected Weapon Display")]
    public Text weaponNameText;
    public Text ammoText;
    public Image selectedWeaponIcon;

    [Header("Colors")]
    public Color selectedColor =
        new Color(1f, 0.48f, 0f, 1f);

    public Color normalColor =
        new Color(0.12f, 0.12f, 0.12f, 0.85f);

    private Color unavailableColor =
        new Color(0.08f, 0.08f, 0.08f, 0.55f);

    private PlayerWeapons playerWeapons;
    private float nextSearchTime;
    private float nextLegacySearch;

    private Transform mobilePanel;
    private GameObject[] legacyObjects;

    private GUIText[] legacyTextObjects;
    private HealthText healthSource;

    private GameObject healthPanel;
    private Image healthFill;
    private Text healthValueText;

    private string[] legacyNames =
    {
        "Psitol",
        "M4",
        "Shoot Gun",
        "Pistol Text",
        "M4 Text",
        "ShootGun Text"
    };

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

    // ==========================================
    // INITIALIZATION
    // ==========================================

    void Start()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);

        for (int i = 0; i < weaponButtons.Length; i++)
        {
            int weaponIndex = i + 1;

            if (weaponButtons[i] != null)
            {
                weaponButtons[i].onClick.AddListener(
                    delegate { SelectWeapon(weaponIndex); }
                );
            }
        }

        FindLegacyHUD();
        FindLegacyText();
        CreateHealthBar();
    }

    // ==========================================
    // FIND OLD MOBILE WEAPON CONTROLS
    // ==========================================

    void FindLegacyHUD()
    {
        GameObject rig = GameObject.Find(
            "CF2-Realistic-FPS-Prefab-Rig"
        );

        if (rig == null)
            return;

        mobilePanel = rig.transform.Find(
            "CF2-Canvas/CF2-Panel"
        );

        if (mobilePanel == null)
            return;

        legacyObjects =
            new GameObject[legacyNames.Length];

        for (int i = 0; i < legacyNames.Length; i++)
        {
            Transform item =
                mobilePanel.Find(legacyNames[i]);

            if (item != null)
                legacyObjects[i] = item.gameObject;
        }

        HideLegacyHUD();
    }

    void HideLegacyHUD()
    {
        if (legacyObjects == null)
            return;

        for (int i = 0; i < legacyObjects.Length; i++)
        {
            if (legacyObjects[i] != null &&
                legacyObjects[i].activeSelf)
            {
                legacyObjects[i].SetActive(false);
            }
        }
    }

    // ==========================================
    // FIND ORIGINAL RFPSP TEXT INDICATORS
    // ==========================================

    void FindLegacyText()
    {
        GUIText[] allTexts =
            FindObjectsOfType<GUIText>();

        System.Collections.Generic.List<GUIText>
            hiddenTexts =
            new System.Collections.Generic.List<GUIText>();

        foreach (GUIText item in allTexts)
        {
            if (item == null)
                continue;

            MonoBehaviour[] scripts =
                item.GetComponents<MonoBehaviour>();

            bool hide = false;

            foreach (MonoBehaviour script in scripts)
            {
                if (script == null)
                    continue;

                string typeName =
                    script.GetType().Name;

                if (typeName == "AmmoText" ||
                    typeName == "HungerText" ||
                    typeName == "ThirstText" ||
                    typeName == "HelpText")
                {
                    hide = true;
                }

                if (typeName == "HealthText")
                {
                    healthSource =
                        script as HealthText;

                    if (healthPanel != null)
                        hide = true;
                }
            }

            if (hide)
            {
                item.enabled = false;
                hiddenTexts.Add(item);
            }
        }

        legacyTextObjects =
            hiddenTexts.ToArray();
    }

    void HideLegacyText()
    {
        if (legacyTextObjects == null)
            return;

        foreach (GUIText item in legacyTextObjects)
        {
            if (item != null && item.enabled)
                item.enabled = false;
        }
    }

    // ==========================================
    // AUTOMATIC HEALTH BAR GENERATION
    // ==========================================

    void CreateHealthBar()
    {
        Transform existing =
            transform.Find("Modern Health Bar");

        if (existing != null)
            return;

        healthPanel = CreateUIObject(
            "Modern Health Bar",
            transform
        );

        SetRect(
            healthPanel,
            new Vector2(0f, 0f),
            new Vector2(100f, 30f),
            new Vector2(180f, 36f)
        );

        Image background =
            healthPanel.AddComponent<Image>();

        background.color =
            new Color(0.04f, 0.04f, 0.04f, 0.85f);

        background.raycastTarget = false;

        // Health heading

        Text heading = CreateUIText(
            "Health Label",
            healthPanel.transform,
            "HEALTH",
            11,
            new Vector2(-51f, 9f),
            new Vector2(65f, 15f)
        );

        heading.color = Color.white;

        // Numeric health display

        healthValueText = CreateUIText(
            "Health Value",
            healthPanel.transform,
            "100 / 100",
            11,
            new Vector2(49f, 9f),
            new Vector2(65f, 15f)
        );

        // Health bar track

        GameObject track = CreateUIObject(
            "Health Track",
            healthPanel.transform
        );

        SetRect(
            track,
            new Vector2(0.5f, 0.5f),
            new Vector2(0f, -8f),
            new Vector2(160f, 9f)
        );

        Image trackImage =
            track.AddComponent<Image>();

        trackImage.color =
            new Color(0.20f, 0.20f, 0.20f, 1f);

        trackImage.raycastTarget = false;

        // Health bar fill

        GameObject fill = CreateUIObject(
            "Health Fill",
            track.transform
        );

        RectTransform fillRect =
            fill.GetComponent<RectTransform>();

        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;

        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        healthFill = fill.AddComponent<Image>();

        healthFill.color =
            new Color(0.20f, 0.85f, 0.35f, 1f);

        healthFill.raycastTarget = false;

        healthPanel.SetActive(false);

        Debug.Log(
            "DARK HUD: Modern health bar generated."
        );
    }

    // ==========================================
    // LIVE HEALTH UPDATE
    // ==========================================

    void UpdateHealthBar()
    {
        if (healthPanel == null ||
            healthFill == null ||
            healthValueText == null)
            return;

        float health;

        if (playerWeapons != null &&
            playerWeapons.FPSPlayerComponent != null)
        {
            health =
                playerWeapons.FPSPlayerComponent.hitPoints;
        }
        else if (healthSource != null)
        {
            health = healthSource.healthGui;
        }
        else
        {
            healthPanel.SetActive(false);
            return;
        }

        health = Mathf.Max(0f, health);

        float percentage =
            Mathf.Clamp01(health / 100f);

        healthPanel.SetActive(true);

        healthValueText.text =
            Mathf.RoundToInt(health).ToString() +
            " / 100";

        RectTransform fillRect =
            healthFill.rectTransform;

        fillRect.anchorMax =
            new Vector2(percentage, 1f);

        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        if (percentage > 0.60f)
        {
            healthFill.color =
                new Color(0.20f, 0.85f, 0.35f, 1f);
        }
        else if (percentage > 0.30f)
        {
            healthFill.color =
                new Color(1f, 0.58f, 0.08f, 1f);
        }
        else
        {
            healthFill.color =
                new Color(0.90f, 0.15f, 0.15f, 1f);
        }
    }

    // ==========================================
    // RUNTIME UPDATE
    // ==========================================

    void Update()
    {
        if (Time.timeScale <= 0f)
            CloseInventory();

        if (playerWeapons == null ||
            !playerWeapons.gameObject.activeInHierarchy)
        {
            if (Time.unscaledTime >= nextSearchTime)
            {
                playerWeapons =
                    FindObjectOfType<PlayerWeapons>();

                nextSearchTime =
                    Time.unscaledTime + 0.5f;
            }
        }

        if (playerWeapons != null &&
            playerWeapons.gameObject.activeInHierarchy)
        {
            UpdateWeaponDisplay();
            UpdateInventory();
        }

        UpdateHealthBar();
    }

    void LateUpdate()
    {
        if (mobilePanel == null)
            FindLegacyHUD();

        HideLegacyHUD();

        if (Time.unscaledTime >= nextLegacySearch)
        {
            FindLegacyText();

            nextLegacySearch =
                Time.unscaledTime + 1f;
        }

        HideLegacyText();
    }

    // ==========================================
    // INVENTORY CONTROL
    // ==========================================

    public void ToggleInventory()
    {
        if (Time.timeScale <= 0f)
            return;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(
                !inventoryPanel.activeSelf
            );
        }
    }

    public void CloseInventory()
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
    }

    // ==========================================
    // EXISTING WEAPON SWITCHING
    // ==========================================

    public void SelectWeapon(int index)
    {
        if (playerWeapons == null)
            return;

        if (playerWeapons.CurrentWeaponBehaviorComponent == null)
            return;

        if (playerWeapons.weaponOrder == null)
            return;

        if (index < 1 ||
            index >= playerWeapons.weaponOrder.Length)
            return;

        if (Time.timeScale <= 0f ||
            Time.timeSinceLevelLoad <= 2f ||
            playerWeapons.switching ||
            playerWeapons.sprintSwitching ||
            playerWeapons.pullGrenadeState ||
            playerWeapons.displayingGrenade ||
            playerWeapons.offhandThrowActive ||
            playerWeapons.CurrentWeaponBehaviorComponent.shooting)
            return;

        if (playerWeapons.FPSPlayerComponent == null ||
            playerWeapons.FPSPlayerComponent.hitPoints < 1f)
            return;

        if (playerWeapons.weaponOrder[index] == null)
            return;

        WeaponBehavior weapon =
            playerWeapons.weaponOrder[index]
            .GetComponent<WeaponBehavior>();

        if (weapon == null ||
            !weapon.haveWeapon ||
            !weapon.cycleSelect)
            return;

        if (index != playerWeapons.currentWeapon)
        {
            playerWeapons.StartCoroutine(
                playerWeapons.SelectWeapon(index)
            );
        }

        CloseInventory();
    }

    // ==========================================
    // SELECTED WEAPON AND AMMUNITION
    // ==========================================

    void UpdateWeaponDisplay()
    {
        WeaponBehavior weapon =
            playerWeapons.CurrentWeaponBehaviorComponent;

        if (weapon == null)
            return;

        int index = playerWeapons.currentWeapon;

        if (weaponNameText != null)
        {
            if (index == 0)
            {
                weaponNameText.text = "UNARMED";
            }
            else if (index >= 1 && index <= 9)
            {
                weaponNameText.text =
                    weaponNames[index - 1].ToUpper();
            }
            else
            {
                weaponNameText.text =
                    weapon.gameObject.name.ToUpper();
            }
        }

        if (ammoText != null)
        {
            if (index == 0 || index == 1 || index == 9)
            {
                ammoText.text = "--";
            }
            else if (index == 8)
            {
                ammoText.text =
                    weapon.ammo.ToString();
            }
            else
            {
                ammoText.text =
                    weapon.bulletsLeft.ToString() +
                    " / " +
                    weapon.ammo.ToString();
            }
        }

        if (selectedWeaponIcon != null)
        {
            Sprite icon = null;

            if (index >= 1 &&
                index <= weaponIcons.Length)
            {
                icon = weaponIcons[index - 1];
            }

            selectedWeaponIcon.sprite = icon;
            selectedWeaponIcon.enabled = icon != null;
        }
    }

    // ==========================================
    // INVENTORY AVAILABILITY AND HIGHLIGHT
    // ==========================================

    void UpdateInventory()
    {
        if (playerWeapons.weaponOrder == null)
            return;

        for (int i = 0; i < 9; i++)
        {
            int index = i + 1;

            if (index >= playerWeapons.weaponOrder.Length)
                continue;

            if (playerWeapons.weaponOrder[index] == null)
                continue;

            WeaponBehavior weapon =
                playerWeapons.weaponOrder[index]
                .GetComponent<WeaponBehavior>();

            if (weapon == null)
                continue;

            bool available =
                weapon.haveWeapon &&
                weapon.cycleSelect;

            if (weaponButtons[i] != null)
            {
                weaponButtons[i].interactable =
                    available;
            }

            if (weaponHighlights[i] != null)
            {
                if (playerWeapons.currentWeapon == index)
                {
                    weaponHighlights[i].color =
                        selectedColor;
                }
                else
                {
                    weaponHighlights[i].color =
                        available
                        ? normalColor
                        : unavailableColor;
                }
            }
        }
    }

    // ==========================================
    // UI GENERATION HELPERS
    // ==========================================

    GameObject CreateUIObject(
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

    void SetRect(
        GameObject obj,
        Vector2 anchor,
        Vector2 position,
        Vector2 size)
    {
        RectTransform rect =
            obj.GetComponent<RectTransform>();

        rect.anchorMin = anchor;
        rect.anchorMax = anchor;

        rect.pivot =
            new Vector2(0.5f, 0.5f);

        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        rect.localScale = Vector3.one;
    }

    Text CreateUIText(
        string objectName,
        Transform parent,
        string content,
        int fontSize,
        Vector2 position,
        Vector2 size)
    {
        GameObject obj =
            CreateUIObject(objectName, parent);

        SetRect(
            obj,
            new Vector2(0.5f, 0.5f),
            position,
            size
        );

        Text text = obj.AddComponent<Text>();

        text.font =
            Resources.GetBuiltinResource<Font>(
                "Arial.ttf"
            );

        text.text = content;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;

        return text;
    }
}