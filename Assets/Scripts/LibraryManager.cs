using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class LibraryManager : MonoBehaviour
{
    public const int PlantCount = 5;
    private const string Prefix = "PlantCollected_";
    [SerializeField] private Image[] plantImages = new Image[PlantCount];
    [SerializeField] private TMP_Text progress;
    private readonly Image[] cards = new Image[PlantCount];
    private readonly GameObject[] locks = new GameObject[PlantCount];
    private readonly Image[] pictures = new Image[PlantCount];
    private Text counter;
    private readonly Text[] plantNames = new Text[PlantCount];
    private RectTransform fill;
    private Font font;
    private Sprite rounded;
    private bool built;
    private static readonly Color Green = new Color32(80,103,54,255);
    private static readonly Color Pale = new Color32(225,231,230,255);
    private static readonly Color Dark = new Color32(47,55,42,255);
    public static bool IsCollected(int id) => id >= 0 && id < PlantCount && PlayerPrefs.GetInt(Prefix + id, 0) == 1;
    public static bool CollectPlant(int id)
    {
        if (id < 0 || id >= PlantCount || IsCollected(id)) return false;
        PlayerPrefs.SetInt(Prefix + id, 1);
        PlayerPrefs.Save();
        return true;
    }
    private void Start() { Build(); Refresh(); }
    private void OnEnable() { if (built) Refresh(); }
    private RectTransform Rect(string name, Transform parent, float x, float y, float w, float h)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.anchorMin = new Vector2(x/398f, 1-(y+h)/649f);
        rt.anchorMax = new Vector2((x+w)/398f, 1-y/649f);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return rt;
    }
    private Image Panel(string name, Transform parent, float x,float y,float w,float h,Color color,bool round=true)
    {
        var image=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Image>();
        image.color=color;
        if(round){image.sprite=rounded;image.type=Image.Type.Sliced;image.pixelsPerUnitMultiplier=1;}
        image.raycastTarget=false;
        return image;
    }
    private Text Label(string name,Transform parent,string value,float x,float y,float w,float h,int size,Color color,TextAnchor alignment=TextAnchor.MiddleCenter)
    {
        var t=Rect(name,parent,x,y,w,h).gameObject.AddComponent<Text>();
        t.font=font;t.text=value;t.fontSize=size;t.color=color;t.alignment=alignment;
        t.resizeTextForBestFit=true;t.resizeTextMinSize=8;t.resizeTextMaxSize=size;t.raycastTarget=false;
        return t;
    }
    private void ButtonAt(string name,Transform parent,string value,float x,float y,float w,float h,System.Action action,bool background)
    {
        var image=Panel(name,parent,x,y,w,h,background?Green:Color.clear,background);
        image.raycastTarget=true;
        var button=image.gameObject.AddComponent<Button>();button.targetGraphic=image;
        button.onClick.AddListener(()=>action());
        Label("Label",parent,value,x,y,w,h,22,Color.white);
    }
    private Sprite MakeRounded()
    {
        const int n=64;const float radius=14;
        var tex=new Texture2D(n,n,TextureFormat.RGBA32,false);
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float dx=Mathf.Max(Mathf.Abs(x+0.5f-n/2f)-(n/2f-radius),0);
            float dy=Mathf.Max(Mathf.Abs(y+0.5f-n/2f)-(n/2f-radius),0);
            tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(radius+0.5f-Mathf.Sqrt(dx*dx+dy*dy))));
        }
        tex.Apply();return Sprite.Create(tex,new Rect(0,0,n,n),new Vector2(.5f,.5f),100,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));
    }
    private void Build()
    {
        if(built)return;
        var sprites=new Sprite[PlantCount];
        for(int i=0;i<PlantCount;i++)if(i<plantImages.Length&&plantImages[i]!=null)sprites[i]=plantImages[i].sprite;
        font=Font.CreateDynamicFontFromOSFont(new[]{"Noto Sans CJK TC","Microsoft JhengHei","PingFang TC","Arial Unicode MS","Arial"},24);
        if(font==null)font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        rounded=MakeRounded();
        for(int i=0;i<transform.childCount;i++)transform.GetChild(i).gameObject.SetActive(false);
        var scaler=GetComponent<CanvasScaler>();
        if(scaler!=null){scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(398,649);scaler.matchWidthOrHeight=.5f;}
        var root=Rect("LibraryDesign",transform,0,0,398,649);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.offsetMin = Vector2.zero;
        root.offsetMax = Vector2.zero;
        Panel("Background",root,0,0,398,649,Color.white,false);
        Panel("LibraryPanel",root,12,16,362,628,Pale);
        Panel("Header",root,12,16,362,62,Green);
        Panel("HeaderBottom",root,12,48,362,30,Green,false);
        Label("Title",root,"Library",100,27,186,40,22,Color.white).fontStyle=FontStyle.Bold;
        ButtonAt("Home",root,"⌂",20,24,34,44,GoHome,false);
        ButtonAt("Library",root,"▥",331,24,34,44,GoLibrary,false);
        Label("Area",root,"Area",27,91,140,40,24,Green,TextAnchor.MiddleLeft);
        counter=Label("Counter",root,"(0/5)",250,91,109,40,24,Green,TextAnchor.MiddleRight);
        var track=Panel("ProgressTrack",root,27,143,332,9,new Color32(155,170,140,255));
        var f=new GameObject("ProgressFill",typeof(RectTransform),typeof(Image));
        fill=f.GetComponent<RectTransform>();fill.SetParent(track.transform,false);fill.anchorMin=Vector2.zero;fill.anchorMax=new Vector2(0,1);fill.offsetMin=fill.offsetMax=Vector2.zero;
        f.GetComponent<Image>().color=Green;f.GetComponent<Image>().raycastTarget=false;
        for(int i=0;i<PlantCount;i++){
            float x=27+(i%2)*171,y=167+(i/2)*135;
            cards[i]=Panel("PlantCard"+i,root,x,y,161,125,Dark);
            pictures[i]=Panel("PlantPicture"+i,root,x+3,y+3,155,119,Color.white,false);
            pictures[i].sprite=sprites[i];pictures[i].preserveAspect=true;
            var overlay=Rect("Locked"+i,root,0,0,398,649);locks[i]=overlay.gameObject;
            var shackle=Panel("LockShackle",overlay,x+69,y+17,23,25,Color.white);
            Panel("ShackleCutout",overlay,x+73,y+22,15,20,Dark);
            Panel("LockBody",overlay,x+65,y+30,31,23,Color.white);
            Panel("Keyhole",overlay,x+78,y+36,5,10,Dark);
            Label("Unknown",overlay,"? ? ?",x,y+65,161,26,20,Color.white);
            Label("LockedLabel",overlay,"未收藏",x,y+90,161,25,16,Color.white);
            plantNames[i]=Label("PlantName"+i,root,new[]{"美人樹","合子草","土丁桂","水丁香","臺灣水龍"}[i],x+5,y+95,151,26,16,Green);
            plantNames[i].gameObject.SetActive(false);
        }
        ButtonAt("Exit",root,"Exit",27,577,332,52,ExitApp,true);
        if(EventSystem.current==null){
            var es=new GameObject("LibraryEventSystem",typeof(EventSystem));
            var inputType=System.Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
            if(inputType!=null)es.AddComponent(inputType);else es.AddComponent<StandaloneInputModule>();
        }
        built=true;
    }
    public void Refresh()
    {
        int count=0;
        for(int i=0;i<PlantCount;i++){
            bool collected=IsCollected(i);if(collected)count++;
            if(built){pictures[i].gameObject.SetActive(collected);locks[i].SetActive(!collected);plantNames[i].gameObject.SetActive(collected);cards[i].color=collected?Color.white:Dark;}
        }
        if(counter!=null)counter.text=$"({count}/{PlantCount})";
        if(fill!=null)fill.anchorMax=new Vector2(count/(float)PlantCount,1);
        if(progress!=null)progress.text=$"({count}/{PlantCount})";
    }
    public void GoHome()=>SceneManager.LoadScene("S1");
    public void GoLibrary()=>Refresh();
    public void ExitApp()=>Application.Quit();
}
