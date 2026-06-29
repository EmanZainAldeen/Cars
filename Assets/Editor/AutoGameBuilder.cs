using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.IO;

// Editor generator available from Tools > Generate Full Racing Game.
public class AutoGameBuilder : EditorWindow
{
    static Material grass, dirt, rock, water, car, box, barrier;
    static readonly Vector3[] points = { new Vector3(-220,4,-210), new Vector3(-150,4,-120), new Vector3(-70,4,-40), new Vector3(0,8,0), new Vector3(70,4,45), new Vector3(145,4,120), new Vector3(220,4,210) };

    [MenuItem("Tools/Generate Full Racing Game")]
    public static void Generate()
    {
        Directory.CreateDirectory("Assets/Scenes"); Directory.CreateDirectory("Assets/GeneratedMaterials");
        CreateMaterials(); CreateMainMenu(); CreateGameScene();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true), new EditorBuildSettingsScene("Assets/Scenes/GameScene.unity", true) };
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("Generated MainMenu and GameScene. Open MainMenu and press Play.");
    }

    static void CreateMaterials()
    {
        grass = Mat("Grass_Generated", new Color(0.18f,0.45f,0.12f)); dirt = Mat("Dirt_Road_Generated", new Color(0.42f,0.25f,0.12f));
        rock = Mat("Rock_Generated", Color.gray); water = Mat("Water_Animated_Generated", new Color(0.05f,0.35f,0.75f,0.65f));
        car = Mat("Car_Red_Generated", Color.red); box = Mat("Time_Box_Generated", Color.yellow); barrier = Mat("Barrier_Generated", new Color(0.55f,0.32f,0.12f));
    }
    static Material Mat(string name, Color color)
    {
        string path = "Assets/GeneratedMaterials/" + name + ".mat";
        var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (existing) return existing;
        var m = new Material(Shader.Find("Standard")); m.name = name; m.color = color;
        if (name.Contains("Water")) { m.SetFloat("_Mode",3); m.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetInt("_ZWrite",0); m.EnableKeyword("_ALPHABLEND_ON"); m.renderQueue=3000; m.mainTexture = CreateWaterTexture(); }
        AssetDatabase.CreateAsset(m, path); return m;
    }

    static void CreateMainMenu()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EnsureEventSystem();
        var canvas = Canvas("Main Menu Canvas"); var logic = new GameObject("MainMenuLogic").AddComponent<MainMenu>();
        Text("AZHAR RACING GAME", canvas.transform, 0, 120, 48);
        Button("PLAY", canvas.transform, 0, 20, logic.Play); Button("QUIT", canvas.transform, 0, -60, logic.Quit);
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainMenu.unity");
    }

    static void CreateGameScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
        EnsureEventSystem();
        RenderSettings.ambientLight = new Color(0.55f,0.58f,0.62f); RenderSettings.fogColor = new Color(0.55f,0.65f,0.75f);
        var sun = new GameObject("Sun"); var light = sun.AddComponent<Light>(); light.type = LightType.Directional; light.intensity = 1.1f; sun.transform.rotation = Quaternion.Euler(45,-35,0);
        var terrain = TerrainObj(); Water(); Track(); var player = Car(); Camera(player.transform); Gameplay(player.GetComponent<CarController>()); Weather(); Nature();
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/GameScene.unity");
    }

    static GameObject TerrainObj()
    {
        var go = Terrain.CreateTerrainGameObject(new TerrainData()); go.name = "500x500 Mountain Terrain"; var td = go.GetComponent<Terrain>().terrainData; td.heightmapResolution=513; td.size=new Vector3(500,300,500);
        float[,] h = new float[513,513];
        for(int y=0;y<513;y++) for(int x=0;x<513;x++){ float nx=x/512f, ny=y/512f; float valley=Mathf.Abs(nx-ny); h[y,x]=Mathf.Clamp01((Mathf.PerlinNoise(nx*5,ny*5)*0.55f+Mathf.PerlinNoise(nx*13,ny*13)*0.25f)-Mathf.Max(0,0.22f-valley)*2.2f); }
        td.SetHeights(0,0,h); go.transform.position = new Vector3(-250,0,-250); go.GetComponent<Terrain>().materialTemplate = grass; return go;
    }
    static void Water(){ var w=GameObject.CreatePrimitive(PrimitiveType.Cube); w.name="Animated Valley Water"; w.transform.position=new Vector3(0,2,0); w.transform.localScale=new Vector3(420,0.1f,34); w.transform.rotation=Quaternion.Euler(0,45,0); w.GetComponent<Renderer>().sharedMaterial=water; w.AddComponent<WaterMovement>(); Object.DestroyImmediate(w.GetComponent<Collider>()); }
    static void Track(){ for(int i=0;i<points.Length-1;i++) Segment(points[i],points[i+1],"Dirt Road",10,0.18f,dirt); Segment(new Vector3(-28,7,-28),new Vector3(28,7,28),"Bridge",13,1.2f,barrier); Segment(new Vector3(-55,4,-55),new Vector3(-28,7,-28),"Entry Ramp",12,0.5f,dirt); Segment(new Vector3(28,7,28),new Vector3(55,4,55),"Exit Ramp",12,0.5f,dirt); for(int i=0;i<points.Length;i+=2){ Barrier(points[i]+Vector3.right*8); Barrier(points[i]-Vector3.right*8);} }
    static void Segment(Vector3 a, Vector3 b, string n, float width, float height, Material m){ var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=n; Vector3 mid=(a+b)/2; float len=Vector3.Distance(a,b); g.transform.position=mid; g.transform.localScale=new Vector3(width,height,len); g.transform.rotation=Quaternion.LookRotation(b-a); g.GetComponent<Renderer>().sharedMaterial=m; }
    static void Barrier(Vector3 p){ var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name="Side Barrier"; g.transform.position=p+Vector3.up*1; g.transform.localScale=new Vector3(2,2,10); g.GetComponent<Renderer>().sharedMaterial=barrier; }
    static GameObject Car(){ var root=new GameObject("Player Car"); root.transform.position=points[0]+Vector3.up*3; var rb=root.AddComponent<Rigidbody>(); root.AddComponent<CarController>(); var body=GameObject.CreatePrimitive(PrimitiveType.Cube); body.name="Car Body"; body.transform.SetParent(root.transform); body.transform.localScale=new Vector3(2,0.8f,4); body.transform.localPosition=Vector3.up*.5f; body.GetComponent<Renderer>().sharedMaterial=car; root.AddComponent<BoxCollider>().size=new Vector3(2,1,4); for(int i=0;i<4;i++){ var wh=GameObject.CreatePrimitive(PrimitiveType.Cylinder); wh.name="Wheel"; wh.transform.SetParent(root.transform); wh.transform.localScale=new Vector3(.45f,.22f,.45f); wh.transform.localRotation=Quaternion.Euler(90,0,0); wh.transform.localPosition=new Vector3(i<2?-1.15f:1.15f,.05f,i%2==0?-1.25f:1.25f); wh.GetComponent<Renderer>().sharedMaterial=rock; Object.DestroyImmediate(wh.GetComponent<Collider>());} return root; }
    static void Camera(Transform t){ var cam=new GameObject("Follow Camera"); var c=cam.AddComponent<Camera>(); c.tag="MainCamera"; cam.transform.position=t.position+new Vector3(0,6,-12); var f=cam.AddComponent<CameraFollow>(); f.target=t; }
    static void Gameplay(CarController carCtrl){ var gm=new GameObject("GameManager").AddComponent<GameManager>(); gm.playerCar=carCtrl; var canvas=Canvas("HUD Canvas"); gm.timeText=Text("Time: 30",canvas.transform,-350,180,24); gm.healthText=Text("Health: 100",canvas.transform,-350,145,24); gm.speedText=Text("Speed: 0 km/h",canvas.transform,-350,110,24); gm.centerMessageText=Text("",canvas.transform,0,0,44); for(int i=1;i<6;i++){ TriggerBox("Time Box",points[i]+Vector3.up*3,box).AddComponent<TimeBox>(); Rock(points[i]+new Vector3(7,2,(i%2==0?8:-8))); } TriggerBox("Finish Line",points[6]+Vector3.up*3,ColorMat("Finish",Color.green)).AddComponent<FinishLine>(); gm.musicSource=new GameObject("Background Music Placeholder Slot").AddComponent<AudioSource>(); gm.collectSound=new GameObject("Collect Sound Placeholder Slot").AddComponent<AudioSource>(); gm.crashSound=new GameObject("Crash Sound Placeholder Slot").AddComponent<AudioSource>(); }
    static GameObject TriggerBox(string n, Vector3 p, Material m){ var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=n; g.transform.position=p; g.transform.localScale=new Vector3(3,3,3); g.GetComponent<Renderer>().sharedMaterial=m; g.GetComponent<Collider>().isTrigger=true; return g; }
    static Material ColorMat(string n, Color c){ var m=new Material(Shader.Find("Standard")); m.color=c; return m; }
    static void Rock(Vector3 p){ var g=GameObject.CreatePrimitive(PrimitiveType.Sphere); g.name="Damage Rock"; g.transform.position=p; g.transform.localScale=Vector3.one*4; g.GetComponent<Renderer>().sharedMaterial=rock; g.AddComponent<ObstacleDamage>(); }
    static void Weather(){ var zone=TriggerBox("Rain Weather Trigger Zone",new Vector3(100,12,100),ColorMat("Zone",new Color(0,0,1,.2f))); zone.transform.localScale=new Vector3(80,25,80); var ps=new GameObject("Rain Particle System").AddComponent<ParticleSystem>(); ps.transform.position=new Vector3(100,35,100); var main=ps.main; main.startLifetime=2; main.startSpeed=25; main.maxParticles=2500; var em=ps.emission; em.rateOverTime=800; var shape=ps.shape; shape.shapeType=ParticleSystemShapeType.Box; shape.scale=new Vector3(80,1,80); var wz=zone.AddComponent<WeatherZone>(); wz.rain=ps; }
    static void Nature(){ for(int i=0;i<80;i++){ float x=Random.Range(-240,240), z=Random.Range(-240,240); if(Mathf.Abs(x-z)<35) continue; var trunk=GameObject.CreatePrimitive(PrimitiveType.Cylinder); trunk.name="Generated Tree"; trunk.transform.position=new Vector3(x,3,z); trunk.transform.localScale=new Vector3(.6f,3,.6f); trunk.GetComponent<Renderer>().sharedMaterial=barrier; var top=GameObject.CreatePrimitive(PrimitiveType.Sphere); top.transform.SetParent(trunk.transform); top.transform.localPosition=new Vector3(0,1,0); top.transform.localScale=Vector3.one*3; top.GetComponent<Renderer>().sharedMaterial=grass; } }
    static Canvas Canvas(string n){ var go=new GameObject(n); var c=go.AddComponent<Canvas>(); c.renderMode=RenderMode.ScreenSpaceOverlay; go.AddComponent<CanvasScaler>(); go.AddComponent<GraphicRaycaster>(); return c; }
    static Text Text(string s, Transform parent, float x, float y, int size){ var go=new GameObject(s); go.transform.SetParent(parent, false); var t=go.AddComponent<Text>(); t.text=s; t.font=Resources.GetBuiltinResource<Font>("Arial.ttf"); t.fontSize=size; t.alignment=TextAnchor.MiddleCenter; t.color=Color.white; var r=t.GetComponent<RectTransform>(); r.sizeDelta=new Vector2(500,80); r.anchoredPosition=new Vector2(x,y); return t; }
    static void Button(string s, Transform p, float x, float y, UnityEngine.Events.UnityAction action){ var g=new GameObject(s+" Button", typeof(RectTransform)); g.transform.SetParent(p, false); var img=g.AddComponent<Image>(); img.color=new Color(.1f,.1f,.1f,.8f); var b=g.AddComponent<Button>(); b.onClick.AddListener(action); var r=g.GetComponent<RectTransform>(); r.sizeDelta=new Vector2(220,55); r.anchoredPosition=new Vector2(x,y); Text(s,g.transform,0,0,28); }
    static void EnsureEventSystem(){ if (Object.FindObjectOfType<EventSystem>()) return; var e = new GameObject("EventSystem"); e.AddComponent<EventSystem>(); e.AddComponent<StandaloneInputModule>(); }
    static Texture2D CreateWaterTexture(){ string path="Assets/GeneratedMaterials/Generated_Water_Texture.png"; var existing=AssetDatabase.LoadAssetAtPath<Texture2D>(path); if(existing) return existing; var tex=new Texture2D(64,64); for(int y=0;y<64;y++) for(int x=0;x<64;x++){ float wave=Mathf.Sin((x+y)*0.35f)*0.08f; tex.SetPixel(x,y,new Color(0.05f+wave,0.32f+wave,0.75f,0.65f)); } tex.Apply(); File.WriteAllBytes(path, tex.EncodeToPNG()); AssetDatabase.ImportAsset(path); return AssetDatabase.LoadAssetAtPath<Texture2D>(path); }
}
