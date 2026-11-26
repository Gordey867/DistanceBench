using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class WorkshopBuilder
{
    static Material Paint(string name, string color)
    {
        string path = "Assets/Settings/" + name + ".mat";
        var result = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (result) return result;
        result = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        ColorUtility.TryParseHtmlString("#" + color, out Color shade);
        result.color = shade;
        AssetDatabase.CreateAsset(result, path);
        return result;
    }
    static GameObject Box(string name, Vector3 center, Vector3 size, Material paint)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = name;
        obj.transform.position = center;
        obj.transform.localScale = size;
        obj.GetComponent<Renderer>().sharedMaterial = paint;
        return obj;
    }
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var blue = Paint("BlueSteel", "24435A");
        var pale = Paint("Ceramic", "D4DEDC");
        var red = Paint("TargetOrange", "F26330");
        var black = Paint("Graphite", "334351");
        Box("Floor", new Vector3(0,-0.05f,0), new Vector3(5,0.1f,5), blue);
        Box("Back wall", new Vector3(0,1.4f,2), new Vector3(5,2.8f,.08f), pale);
        Box("Side wall", new Vector3(-2.5f,1.4f,0), new Vector3(.08f,2.8f,4), pale);
        Box("Bench top", new Vector3(0,.8f,0), new Vector3(1.4f,.08f,.7f), pale);
        foreach(float x in new[]{-.58f,.58f}) foreach(float z in new[]{-.25f,.25f})
            Box("Bench leg", new Vector3(x,.39f,z), new Vector3(.06f,.78f,.06f), blue);
        Box("Optical rail", new Vector3(0,.855f,0), new Vector3(.70f,.03f,.13f), black);
        for(int i=0;i<=30;i++)
            Object.DestroyImmediate(Box("Scale " + i, new Vector3(-.23f+.01f*i,.872f,-.052f), new Vector3(.001f,.002f,i%5==0?.02f:.009f), pale).GetComponent<Collider>());
        Box("Rail stop", new Vector3(.29f,.904f,0), new Vector3(.018f,.07f,.11f), red);
        var sensor = Box("Distance sensor", new Vector3(-.25f,.92f,0), new Vector3(.065f,.10f,.09f), blue);
        var glass = Box("Emitter", new Vector3(-.216f,.926f,0), new Vector3(.005f,.035f,.035f), red);
        glass.transform.SetParent(sensor.transform,true);
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets","Prefabs");
        PrefabUtility.SaveAsPrefabAssetAndConnect(sensor,"Assets/Prefabs/DistanceSensor.prefab",InteractionMode.AutomatedAction);
        var target = Box("Reference target", new Vector3(-.16f,1.02f,0), new Vector3(.02f,.10f,.08f), red);
        var body = target.AddComponent<Rigidbody>();
        body.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionZ;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        target.AddComponent<BenchTarget>();
        var zone = new GameObject("Checkpoint 150 mm",typeof(BoxCollider));
        zone.transform.position = new Vector3(-.066f,.94f,0);
        var trigger = zone.GetComponent<BoxCollider>(); trigger.size = new Vector3(.008f,.12f,.12f); trigger.isTrigger=true;
        var light = new GameObject("Work light",typeof(Light)).GetComponent<Light>();
        light.type=LightType.Directional; light.intensity=2; light.transform.rotation=Quaternion.Euler(45,-25,0);
        RenderSettings.ambientLight = Color.gray;
        var cam = new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));
        cam.tag="MainCamera"; cam.transform.position=new Vector3(.62f,1.34f,-.90f); cam.transform.LookAt(new Vector3(0,.86f,0));
        cam.GetComponent<Camera>().nearClipPlane=.01f;
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/Workshop.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene.path,true)};
        AssetDatabase.SaveAssets();
    }
}
