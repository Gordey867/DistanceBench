using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Meta.XR.MRUtilityKit;

public static class MixedWorkshop
{
    public static void Build()
    {
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var rig=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.meta.xr.sdk.core/Prefabs/OVRCameraRig.prefab"));
        var manager=rig.GetComponent<OVRManager>();
        manager.isInsightPassthroughEnabled=true; rig.AddComponent<OVRPassthroughLayer>();
        foreach(var camera in rig.GetComponentsInChildren<Camera>(true))
        {camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;}
        var mr=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Packages/com.meta.xr.mrutilitykit/Core/Tools/MRUK.prefab"));
        mr.GetComponent<MRUK>().SceneSettings.DataSource=MRUK.SceneDataSource.Device;
        var sensor=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/DistanceSensor.prefab"));
        var card=new GameObject("Картка DT-3");var text=card.AddComponent<TextMesh>();
        text.text="DT-3   Оптичний датчик\n50 / 100 / 150 мм   ±2 мм";text.fontSize=48;text.characterSize=.005f;text.anchor=TextAnchor.MiddleCenter;
        text.alignment=TextAlignment.Center;text.color=new Color32(22,37,44,255);
        var controller=new GameObject("Розміщення на столі").AddComponent<RoomBench>();controller.instrument=sensor.transform;controller.card=card;
        var light=new GameObject("Світло",typeof(Light)).GetComponent<Light>();light.type=LightType.Directional;light.transform.rotation=Quaternion.Euler(50,-30,0);
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/MixedBench.unity");
    }
}
