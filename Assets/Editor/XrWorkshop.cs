using System;
using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEditor.SceneManagement;
using UnityEditor.XR.Management;
using UnityEditor.XR.Management.Metadata;
using UnityEditor.XR.OpenXR.Features;
using UnityEngine;
using UnityEngine.XR.Management;
using UnityEngine.XR.OpenXR;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;

public static class XrWorkshop
{
    public static void ImportRig()
    {
        Import("com.unity.xr.interaction.toolkit","Starter Assets");
    }
    public static void Import(string package, string name)
    {
        var sample=Sample.FindByPackage(package,null).First(s=>s.displayName==name);
        if (!sample.isImported && !sample.Import(Sample.ImportOptions.HideImportWindow)) throw new Exception("Import failed: "+name);
    }
    public static void Configure()
    {
        if (!EditorBuildSettings.TryGetConfigObject<XRGeneralSettingsPerBuildTarget>(XRGeneralSettings.k_SettingsKey,out var targets))
        {
            targets=ScriptableObject.CreateInstance<XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(targets,"Assets/Settings/XRTargets.asset");
            EditorBuildSettings.AddConfigObject(XRGeneralSettings.k_SettingsKey,targets,true);
        }
        // Create the package settings asset on the first run in a new project.
        var settingsType=typeof(FeatureHelpers).Assembly.GetType("UnityEditor.XR.OpenXR.OpenXRPackageSettings",true);
        settingsType.GetMethod("GetOrCreateInstance").Invoke(null,null);
        foreach(var group in new[]{BuildTargetGroup.Standalone,BuildTargetGroup.Android})
        {
            if (group==BuildTargetGroup.Android && !BuildPipeline.IsBuildTargetSupported(group,BuildTarget.Android)) continue;
            if (!targets.HasManagerSettingsForBuildTarget(group)) targets.CreateDefaultManagerSettingsForBuildTarget(group);
            var manager=targets.ManagerSettingsForBuildTarget(group);
            if (!XRPackageMetadataStore.AssignLoader(manager,"UnityEngine.XR.OpenXR.OpenXRLoader",group))
                throw new Exception("OpenXR loader not available: "+group);
            FeatureHelpers.RefreshFeatures(group);
            foreach(var feature in OpenXRSettings.GetSettingsForBuildTargetGroup(group).GetFeatures())
            {
                string id=feature.GetType().Name;
                if (new[]{"OculusTouchControllerProfile","MetaQuestTouchPlusControllerProfile","HandInteractionProfile","HandTracking","MetaHandTrackingAim","MetaXRFeature","MetaXRSpatialEntityFeature"}.Contains(id))
                { feature.enabled=true; EditorUtility.SetDirty(feature); }
            }
            EditorUtility.SetDirty(manager);
        }
        EditorUtility.SetDirty(targets); AssetDatabase.SaveAssets();
    }
    public static GameObject Rig(string name)
    {
        string path=AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Samples"}).Select(AssetDatabase.GUIDToAssetPath).First(p=>p.EndsWith("/"+name+".prefab",StringComparison.Ordinal));
        return (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path));
    }
    public static void Build()
    {
        Configure();
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/Workshop.unity");
        UnityEngine.Object.DestroyImmediate(Camera.main.gameObject);
        var rig=Rig("XR Origin (XR Rig)"); rig.transform.position=new Vector3(0,0,-1);
        new GameObject("Interaction manager",typeof(XRInteractionManager));
        var floor=GameObject.Find("Floor").AddComponent<TeleportationArea>();
        floor.interactionLayers=unchecked((int)0x80000000);
        var sensor=GameObject.Find("Distance sensor");
        sensor.transform.position=new Vector3(-.45f,.94f,.14f);
        sensor.AddComponent<Rigidbody>(); var grab=sensor.AddComponent<XRGrabInteractable>();
        var target=GameObject.Find("Reference target");
        UnityEngine.Object.DestroyImmediate(target.GetComponent<BenchTarget>());
        target.GetComponent<Rigidbody>().constraints=RigidbodyConstraints.None; target.AddComponent<XRGrabInteractable>();
        var dock=new GameObject("Sensor socket",typeof(SphereCollider)); dock.transform.position=new Vector3(-.25f,.92f,0);
        var area=dock.GetComponent<SphereCollider>(); area.radius=.057f;area.isTrigger=true;
        var socket=dock.AddComponent<SensorSocket>();socket.sensor=grab;
        var lamp=GameObject.CreatePrimitive(PrimitiveType.Sphere);lamp.name="Socket indicator";
        lamp.transform.position=dock.transform.position+new Vector3(0,-.045f,-.075f);lamp.transform.localScale=Vector3.one*.024f;
        UnityEngine.Object.DestroyImmediate(lamp.GetComponent<Collider>()); socket.indicator=lamp.GetComponent<Renderer>();
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/ControllerBench.unity");
    }
}
