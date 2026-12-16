using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.IO;

public static class DarkMissionSelectionBuilder
{
    private const string Folder = "Assets/DarkMissionUI";
    private const string RootName = "Dark Mission Selection UI";
    private static readonly Color Orange = new Color(1f,.48f,.05f);
    private static readonly Color White = new Color(.96f,.96f,.96f);
    private static Font font;
    private static Sprite normal, selected, completed, locked;
    private static readonly string[] Titles = { "THE MYSTERIOUS MAN", "ENEMY TERRITORY", "FINDING FATHER", "ELIMINATE THE THREAT", "THE CIVILIAN" };

    [MenuItem("Dark Tools/Mission Selection/Build Tactical Interface")]
    public static void Build()
    {
        if (Application.isPlaying || SceneManager.GetActiveScene().name != "LevelSelection") { EditorUtility.DisplayDialog("DARK", "Open LevelSelection.unity outside Play Mode.", "OK"); return; }
        Canvas canvas = Object.FindObjectOfType<Canvas>();
        LevelSelectionController controller = Object.FindObjectOfType<LevelSelectionController>();
        if (canvas == null || controller == null) { EditorUtility.DisplayDialog("DARK", "Canvas or LevelSelectionController missing.", "OK"); return; }
        Sprite[] shots = new Sprite[5];
        for (int i = 0; i < 5; i++)
        {
            string path = Folder + "/Thumbnails/Mission" + (i + 1).ToString("00") + ".png";
            shots[i] = Import(path, false);
            if (shots[i] == null) { EditorUtility.DisplayDialog("Missing thumbnail", path, "OK"); return; }
        }
        Directory.CreateDirectory(Folder + "/Graphics");
        font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        normal = Frame("FinalNormalFrame", Orange, false);
        selected = Frame("FinalSelectedFrame", new Color(1f,.68f,.08f), true);
        completed = Frame("FinalCompletedFrame", new Color(.31f,.85f,.12f), false);
        locked = Frame("FinalLockedFrame", new Color(.62f,.65f,.68f), false);
        Sprite lockIcon = Icon("FinalLockIcon", false);
        Sprite checkIcon = Icon("FinalCompletedIcon", true);
        Sprite logo = Import(Folder + "/Graphics/GameLogo.png", false);
        Sprite background = Import(Folder + "/Graphics/MenuBackground.png", false);
        if (background == null) background = shots[1];
        Undo.RegisterFullObjectHierarchyUndo(canvas.gameObject, "Build DARK mission menu");
        Undo.RegisterCompleteObjectUndo(controller.gameObject, "Connect DARK mission menu");
        Transform old = canvas.transform.Find(RootName);
        if (old != null) Undo.DestroyObjectImmediate(old.gameObject);
        for (int i = 0; i < canvas.transform.childCount; i++)
        {
            Transform child = canvas.transform.GetChild(i);
            if ((child.name == "Image" || child.name == "Back" || child.name.StartsWith("Level")) && child.GetComponentInChildren<LevelSelectionController>(true) == null) child.gameObject.SetActive(false);
        }
        CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
        if (scaler == null) scaler = Undo.AddComponent<CanvasScaler>(canvas.gameObject);
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920,1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        RectTransform root = Panel(canvas.transform, RootName, 0,0,1920,1080, Color.black, null);
        Stretch(root);
        RectTransform bg = Panel(root,"Background Environment",0,0,1920,1080,new Color(.55f,.55f,.55f),background);
        Stretch(bg);
        RectTransform shade = Panel(root,"Dark Background Overlay",0,0,1920,1080,new Color(0,0,0,.48f),null);
        Stretch(shade);
        RectTransform layout = Panel(root,"Responsive Layout",0,0,1920,1080,Color.clear,null);
        DarkMissionSelectionUI ui = controller.GetComponent<DarkMissionSelectionUI>();
        if (ui == null) ui = Undo.AddComponent<DarkMissionSelectionUI>(controller.gameObject);
        Undo.RecordObject(ui,"Connect DARK mission UI");
        ui.enabled = true; ui.controller = controller; ui.root = root; ui.layout = layout;
        ui.normalFrame = normal; ui.selectedFrame = selected; ui.completedFrame = completed; ui.lockedFrame = locked; ui.lockIcon = lockIcon; ui.completedIcon = checkIcon;
        ui.cardFrames = new Image[5]; ui.statusFrames = new Image[5]; ui.thumbnails = new Image[5]; ui.badges = new Image[5]; ui.progressSegments = new Image[5]; ui.statusLabels = new Text[5]; ui.numberLabels = new Text[5]; ui.cardButtons = new Button[5];
        if (logo != null)
        {
            Image logoImage = Panel(layout,"Game Logo",0,427,780,184,Color.white,logo).GetComponent<Image>(); logoImage.type = Image.Type.Simple; logoImage.preserveAspect = true;
        }
        else
        {
            Text title = Label(layout,"Game Title","DARK",0,461,760,108,98,White);
            Shadow shadow = title.gameObject.AddComponent<Shadow>(); shadow.effectColor = new Color(.3f,.32f,.35f); shadow.effectDistance = new Vector2(3,-4);
            Label(layout,"Game Subtitle","OPERATION REDEMPTION",0,381,900,52,39,Orange);
        }
        Button back = Btn(layout,"Back","<  BACK",-815,447,230,76,normal); UnityEventTools.AddPersistentListener(back.onClick, controller.Back);
        RectTransform progress = Panel(layout,"Progress Panel",755,439,365,118,Color.white,normal);
        ui.progressText = Label(progress,"Progress Text","CAMPAIGN PROGRESS   0 / 5",0,22,340,45,24,White);
        for(int i=0;i<5;i++) ui.progressSegments[i] = Panel(progress,"Segment " + i,-112+i*56,-25,48,20,new Color(.24f,.25f,.27f),null).GetComponent<Image>();
        RectTransform heading = Panel(layout,"Mission Selection Heading",0,303,740,70,Color.white,normal);
        Label(heading,"Heading Label","MISSION SELECTION",0,0,700,58,38,White);
        RectTransform cards = Panel(layout,"Mission Cards",0,6,1760,478,Color.clear,null);
        for(int i=0;i<5;i++)
        {
            int level=i+1;
            RectTransform card = Panel(cards,"Mission " + level.ToString("00"),-704+i*352,0,326,470,Color.white,i==0?selected:locked);
            ui.cardFrames[i]=card.GetComponent<Image>();
            Button button=card.gameObject.AddComponent<Button>(); button.targetGraphic=ui.cardFrames[i]; button.transition=Selectable.Transition.None; ui.cardFrames[i].raycastTarget=true; ui.cardButtons[i]=button;
            UnityEventTools.AddIntPersistentListener(button.onClick,ui.OnMissionTap,level);
            ui.numberLabels[i]=Label(card,"Mission Number","MISSION "+level.ToString("00"),0,194,300,52,32,White);
            RectTransform thumb=Panel(card,"Thumbnail",0,43,296,220,Color.white,shots[i]); ui.thumbnails[i]=thumb.GetComponent<Image>(); ui.thumbnails[i].type=Image.Type.Simple; ui.thumbnails[i].preserveAspect=true;
            ui.badges[i]=Panel(card,"Status Icon",112,119,52,52,Color.white,lockIcon).GetComponent<Image>(); ui.badges[i].type=Image.Type.Simple; ui.badges[i].preserveAspect=true; ui.badges[i].gameObject.SetActive(i!=0);
            Label(card,"Mission Title",Titles[i],0,-112,288,72,29,White);
            RectTransform status=Panel(card,"Status Panel",0,-195,278,58,Color.white,i==0?normal:locked); ui.statusFrames[i]=status.GetComponent<Image>();
            ui.statusLabels[i]=Label(status,"Status Label",i==0?"PLAY":"LOCKED",0,0,260,50,26,i==0?Orange:Color.grey);
        }
        RectTransform detail=Panel(layout,"Mission Details",-238,-375,1360,210,Color.white,normal);
        ui.detailTitle=Label(detail,"Selected Mission Title","MISSION 01 - THE MYSTERIOUS MAN",-310,62,690,58,32,Orange); ui.detailTitle.alignment=TextAnchor.MiddleLeft;
        ui.detailDescription=Label(detail,"Selected Mission Description","Explore the jungle and locate the mysterious man.",-310,-25,690,100,27,White); ui.detailDescription.alignment=TextAnchor.MiddleLeft; ui.detailDescription.fontStyle=FontStyle.Normal;
        Panel(detail,"Divider",63,0,3,156,Orange,null);
        Text objectiveHeading=Label(detail,"Objective Heading","OBJECTIVE",360,57,515,48,30,Orange); objectiveHeading.alignment=TextAnchor.MiddleLeft;
        ui.detailObjective=Label(detail,"Objectives","FIND THE MYSTERIOUS MAN",360,-26,515,104,25,White); ui.detailObjective.alignment=TextAnchor.MiddleLeft;
        ui.startButton=Btn(layout,"Start Mission","START MISSION  >>",702,-375,430,112,selected);
        ui.startLabel=ui.startButton.transform.Find("Label").GetComponent<Text>(); UnityEventTools.AddPersistentListener(ui.startButton.onClick,controller.StartSelectedMission);
        EditorUtility.SetDirty(ui); EditorUtility.SetDirty(canvas); EditorSceneManager.MarkSceneDirty(canvas.gameObject.scene); AssetDatabase.SaveAssets(); Selection.activeGameObject=root.gameObject;
        EditorUtility.DisplayDialog("DARK", "Final menu built. Save the scene with Ctrl+S, then test Play Mode.", "OK");
    }
    private static RectTransform Panel(Transform parent,string name,float x,float y,float w,float h,Color color,Sprite sprite)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(Image)); Undo.RegisterCreatedObjectUndo(go,"Create DARK UI"); go.transform.SetParent(parent,false); RectTransform r=go.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h); Image im=go.GetComponent<Image>(); im.color=color; im.sprite=sprite; im.raycastTarget=false; if(sprite!=null && sprite.border.sqrMagnitude>0) im.type=Image.Type.Sliced; return r;
    }
    private static void Stretch(RectTransform r) { r.anchorMin=Vector2.zero; r.anchorMax=Vector2.one; r.offsetMin=r.offsetMax=Vector2.zero; }
    private static Text Label(Transform parent,string name,string value,float x,float y,float w,float h,int size,Color color)
    {
        GameObject go=new GameObject(name,typeof(RectTransform),typeof(Text)); Undo.RegisterCreatedObjectUndo(go,"Create DARK label"); go.transform.SetParent(parent,false); RectTransform r=go.GetComponent<RectTransform>(); r.anchorMin=r.anchorMax=r.pivot=new Vector2(.5f,.5f); r.anchoredPosition=new Vector2(x,y); r.sizeDelta=new Vector2(w,h); Text t=go.GetComponent<Text>(); t.font=font; t.text=value; t.color=color; t.fontSize=size; t.fontStyle=FontStyle.Bold; t.alignment=TextAnchor.MiddleCenter; t.resizeTextForBestFit=true; t.resizeTextMinSize=14; t.resizeTextMaxSize=size; t.raycastTarget=false; return t;
    }
    private static Button Btn(Transform p,string name,string value,float x,float y,float w,float h,Sprite frame)
    {
        RectTransform r=Panel(p,name,x,y,w,h,Color.white,frame); Image im=r.GetComponent<Image>(); im.raycastTarget=true; Button b=r.gameObject.AddComponent<Button>(); b.targetGraphic=im; Label(r,"Label",value,0,0,w-24,h-14,32,White); return b;
    }
    private static Sprite Import(string path,bool sliced)
    {
        if(!File.Exists(path)) return null; AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport); TextureImporter imp=AssetImporter.GetAtPath(path) as TextureImporter; if(imp==null)return null; imp.textureType=TextureImporterType.Sprite; imp.spriteImportMode=SpriteImportMode.Single; imp.mipmapEnabled=false; imp.spriteBorder=sliced?new Vector4(36,36,36,36):Vector4.zero; imp.SaveAndReimport(); return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    private static Sprite Save(Texture2D t,string name,bool sliced)
    { string path=Folder+"/Graphics/"+name+".png"; t.Apply(); File.WriteAllBytes(path,t.EncodeToPNG()); Object.DestroyImmediate(t); return Import(path,sliced); }
    private static Sprite Frame(string name,Color edge,bool glow)
    {
        int w=192,h=192; Texture2D t=new Texture2D(w,h,TextureFormat.RGBA32,false); Color[] px=new Color[w*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++) { int a=Mathf.Min(x,w-1-x),b=Mathf.Min(y,h-1-y); int d=Mathf.Min(Mathf.Min(a,b),a+b-22); Color c=Color.clear; if(d>=0){float shade=Mathf.Lerp(.025f,.12f,(float)y/h); c=new Color(shade,shade,shade+.015f,.98f); if(d< (glow?7:4))c=Color.Lerp(edge,Color.white,(y>h/2?.35f:.08f)); else if(d<(glow?10:6))c=new Color(.28f,.29f,.31f); } px[y*w+x]=c; }
        t.SetPixels(px); return Save(t,name,true);
    }
    private static Sprite Icon(string name,bool tick)
    {
        int s=128; Texture2D t=new Texture2D(s,s,TextureFormat.RGBA32,false); Color[] px=new Color[s*s];
        for(int y=0;y<s;y++)for(int x=0;x<s;x++) { Vector2 p=new Vector2(x,y); Color c=Color.clear; if(tick){ if((p-new Vector2(64,64)).magnitude<59)c=new Color(.08f,.45f,.04f,.98f); if(Distance(p,new Vector2(31,63),new Vector2(53,40))<8 || Distance(p,new Vector2(53,40),new Vector2(96,86))<8)c=Color.white; } else { float radius=Vector2.Distance(p,new Vector2(64,76)); bool shackle=y>=69&&radius>=25&&radius<=36; bool body=x>=25&&x<=103&&y>=15&&y<=72; if(shackle||body)c=new Color(.86f,.88f,.9f); if(body&&((p-new Vector2(64,49)).magnitude<9||(x>=60&&x<=68&&y>=28&&y<=49)))c=new Color(.12f,.13f,.14f); } px[y*s+x]=c; }
        t.SetPixels(px); return Save(t,name,false);
    }
    private static float Distance(Vector2 p,Vector2 a,Vector2 b) { Vector2 v=b-a; return Vector2.Distance(p,a+Mathf.Clamp01(Vector2.Dot(p-a,v)/v.sqrMagnitude)*v); }
}
