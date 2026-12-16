using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public static class DarkMainMenuBuilder
{
    const string Root = "Dark Main Menu UI";
    const string Graphics = "Assets/DarkMissionUI/Graphics/";
    static readonly Color Orange = new Color(1f,.48f,.05f);
    static Font font;
    static Sprite normal, selected;
    [MenuItem("Dark Tools/Main Menu/Build Tactical Main Menu")]
    public static void Build()
    {
        if (Application.isPlaying || SceneManager.GetActiveScene().name != "Main Menu") { EditorUtility.DisplayDialog("DARK", "Open Main Menu.unity outside Play Mode.", "OK"); return; }
        MenuController c = Object.FindObjectOfType<MenuController>();
        if (c == null || c.levelselection == null || c.ExitDialogue == null) { EditorUtility.DisplayDialog("DARK", "MenuController or legacy panel references missing. Check Inspector.", "OK"); return; }
        normal = AssetDatabase.LoadAssetAtPath<Sprite>(Graphics + "FinalNormalFrame.png");
        selected = AssetDatabase.LoadAssetAtPath<Sprite>(Graphics + "FinalSelectedFrame.png");
        if (normal == null || selected == null) { EditorUtility.DisplayDialog("DARK", "Mission selection frame assets missing. Run the mission selection builder first.", "OK"); return; }
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        GameObject old = GameObject.Find(Root); if (old != null) Undo.DestroyObjectImmediate(old);
        GameObject go = new GameObject(Root, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(DarkMainMenuUI));
        Undo.RegisterCreatedObjectUndo(go,"Build DARK main menu");
        Canvas cv = go.GetComponent<Canvas>(); cv.renderMode = RenderMode.ScreenSpaceOverlay;
        Canvas legacy = c.levelselection.GetComponentInParent<Canvas>(); cv.sortingOrder = legacy != null ? legacy.sortingOrder + 10 : 10;
        CanvasScaler scaler = go.GetComponent<CanvasScaler>(); scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution = new Vector2(1920,1080); scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        DarkMainMenuUI ui = go.GetComponent<DarkMainMenuUI>(); ui.controller = c; ui.menuCanvas = cv;
        Sprite bg = AssetDatabase.LoadAssetAtPath<Sprite>(Graphics + "MenuBackground.png");
        if (bg == null) bg = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/DarkMissionUI/Thumbnails/Mission02.png");
        Image background = Box(go.transform,"Background",0,0,1920,1080,Color.white,bg); Stretch(background.rectTransform);
        Stretch(Box(go.transform,"Shade",0,0,1920,1080,new Color(0,0,0,.58f),null).rectTransform);
        RectTransform layout = Rect(go.transform,"Layout",0,0,1920,1080);
        Sprite logo = AssetDatabase.LoadAssetAtPath<Sprite>(Graphics + "GameLogo.png");
        if (logo != null) { Image im = Box(layout,"Logo",-430,365,850,260,Color.white,logo); im.preserveAspect = true; }
        else { Label(layout,"Title","DARK",-430,420,850,150,132,Color.white); Label(layout,"Subtitle","OPERATION REDEMPTION",-430,323,850,65,44,Orange); }
        ui.campaignButton = ButtonAt(layout,"Campaign","START CAMPAIGN  >>",-430,170,750,104,selected,c.Play);
        ButtonAt(layout,"Settings","SETTINGS",-430,20,750,100,normal,ui.OpenSettings);
        ButtonAt(layout,"Exit","EXIT GAME",-430,-130,750,100,normal,ui.OpenExit);
        ui.navigation = layout.gameObject;
        Image settings = Box(go.transform,"Dark Audio Settings",0,0,1200,880,Color.white,normal);
        settings.type = Image.Type.Sliced;
        ui.settingsPanel = settings.gameObject;
        Label(settings.transform,"Heading","SETTINGS",0,355,900,70,52,Orange);
        Label(settings.transform,"Volume title","MASTER VOLUME",0,245,850,60,38,Color.white);
        ui.volumeText = Label(settings.transform,"Volume value","100%",0,177,850,55,34,Color.white);
        RectTransform sliderRect = Rect(settings.transform,"Volume slider",0,100,680,65);
        Slider slider = sliderRect.gameObject.AddComponent<Slider>();
        Image track = Box(sliderRect,"Track",0,0,640,20,new Color(.25f,.27f,.29f),null);
        track.raycastTarget = true;
        RectTransform fillArea = Rect(sliderRect,"Fill area",0,0,640,20);
        Image fill = Box(fillArea,"Fill",0,0,640,20,Orange,null);
        Stretch(fill.rectTransform);
        RectTransform handleArea = Rect(sliderRect,"Handle area",0,0,640,65);
        Image handle = Box(handleArea,"Handle",0,0,28,44,Color.white,null);
        handle.rectTransform.anchorMin = handle.rectTransform.anchorMax = new Vector2(0f,.5f);
        handle.rectTransform.anchoredPosition = Vector2.zero;
        handle.raycastTarget = true;
        slider.fillRect = fill.rectTransform;
        slider.handleRect = handle.rectTransform;
        slider.targetGraphic = handle;
        slider.minValue = 0; slider.maxValue = 1;
        slider.direction = Slider.Direction.LeftToRight; slider.value = 1;
        Label(settings.transform,"Minimum volume","0%",-320,44,100,35,24,Color.white);
        Label(settings.transform,"Maximum volume","100%",320,44,100,35,24,Color.white);
        ui.volumeSlider = slider;
        Label(settings.transform,"Difficulty heading","CAMPAIGN DIFFICULTY",0,-40,1000,60,38,Orange);
        ui.difficultyNormal = normal; ui.difficultySelected = selected;
        ui.difficultyButtons = new Image[3];
        ui.difficultyButtons[0] = ButtonAt(settings.transform,"Easy","EASY",-360,-135,320,95,normal,ui.Easy).transform.parent.GetComponent<Image>();
        ui.difficultyButtons[1] = ButtonAt(settings.transform,"Normal","NORMAL",0,-135,320,95,selected,ui.Normal).transform.parent.GetComponent<Image>();
        ui.difficultyButtons[2] = ButtonAt(settings.transform,"Expert","EXPERT",360,-135,320,95,normal,ui.Expert).transform.parent.GetComponent<Image>();
        ui.difficultyDescription = Label(settings.transform,"Difficulty description","Balanced tactical combat",0,-230,1050,65,30,Color.white);
        ButtonAt(settings.transform,"Back","< BACK",0,-340,500,100,selected,ui.CloseSettings);
        settings.gameObject.SetActive(false);
        Image exit = Box(go.transform,"Dark Exit Confirmation",0,0,1000,480,Color.white,normal);
        exit.type = Image.Type.Sliced;
        ui.exitPanel = exit.gameObject;
        Label(exit.transform,"Heading","EXIT GAME",0,155,900,75,54,Orange);
        Label(exit.transform,"Question","Are you sure you want to exit?",0,45,880,90,38,Color.white);
        ButtonAt(exit.transform,"Confirm","YES - EXIT",-235,-125,420,100,normal,ui.ConfirmExit);
        ButtonAt(exit.transform,"Cancel","NO - BACK",235,-125,420,100,selected,ui.CancelExit);
        exit.gameObject.SetActive(false);
        Image panel = Box(layout,"Progress panel",570,350,570,170,Color.white,normal); panel.type = Image.Type.Sliced;
        ui.progressText = Label(panel.transform,"Progress","CAMPAIGN PROGRESS",0,40,530,65,30,Color.white);
        ui.segments = new Image[5]; for(int i=0;i<5;i++) ui.segments[i] = Box(panel.transform,"Segment "+i,-200+i*100,-35,88,28,new Color(.22f,.24f,.26f),null);
        ui.nextMission = Label(layout,"Next mission","NEXT MISSION",-430,-350,850,100,30,Orange);
        Label(layout,"Footer","TACTICAL CAMPAIGN  /  FIVE MISSIONS",0,-485,1450,50,25,new Color(.8f,.8f,.8f));
        // Keep legacy Canvas resolution and all original panel references intact.
        EditorUtility.SetDirty(ui); EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorUtility.DisplayDialog("DARK", "Main menu built. Save scene, then enter Play Mode. New audio settings and tactical exit confirmation.", "OK");
    }
    static RectTransform Rect(Transform p,string name,float x,float y,float w,float h)
    { GameObject g = new GameObject(name,typeof(RectTransform)); g.transform.SetParent(p,false); RectTransform r = (RectTransform)g.transform; r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h); return r; }
    static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
    static Image Box(Transform p,string name,float x,float y,float w,float h,Color color,Sprite sprite)
    { Image im=Rect(p,name,x,y,w,h).gameObject.AddComponent<Image>(); im.color=color; im.sprite=sprite; im.raycastTarget=false; return im; }
    static Text Label(Transform p,string name,string value,float x,float y,float w,float h,int size,Color color)
    { Text t=Rect(p,name,x,y,w,h).gameObject.AddComponent<Text>(); t.font=font; t.fontStyle=FontStyle.Bold; t.fontSize=size; t.alignment=TextAnchor.MiddleCenter; t.color=color; t.text=value; t.raycastTarget=false; t.resizeTextForBestFit=true; t.resizeTextMinSize=16; t.resizeTextMaxSize=size; return t; }
    static Text ButtonAt(Transform p,string name,string value,float x,float y,float w,float h,Sprite sprite,UnityAction action)
    { Image im=Box(p,name,x,y,w,h,Color.white,sprite); im.type=Image.Type.Sliced; im.raycastTarget=true; Button b=im.gameObject.AddComponent<Button>(); b.targetGraphic=im; UnityEventTools.AddPersistentListener(b.onClick,action); return Label(im.transform,"Label",value,0,0,w-40,h-12,38,Color.white); }
}
