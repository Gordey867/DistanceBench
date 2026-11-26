using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine;
using Unity.XR.CoreUtils;

public static class HandsWorkshop
{
    public static void ImportHands()
    {
        XrWorkshop.Import("com.unity.xr.hands","HandVisualizer");
        XrWorkshop.Import("com.unity.xr.interaction.toolkit","Hands Interaction Demo");
    }
    public static void Build()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/SpatialForm.unity");
        var original=Object.FindFirstObjectByType<XROrigin>();
        var position=original.transform.position;Object.DestroyImmediate(original.gameObject);
        var hands=XrWorkshop.Rig("XR Origin Hands (XR Rig)");hands.transform.position=position;
        var panel=Object.FindFirstObjectByType<BenchPanel>();
        const string buttonPath="Assets/Samples/XR Interaction Toolkit/3.7.0/Hands Interaction Demo/DemoAssets/Prefabs/PokeButton.prefab";
        var key=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(buttonPath));
        key.name="Кнопка запису виміру";
        key.transform.position=new Vector3(.33f,.90f,-.18f);
        UnityEventTools.AddVoidPersistentListener(key.GetComponent<XRBaseInteractable>().selectEntered,panel.Save);
        var caption=new GameObject("Напис кнопки").AddComponent<TextMesh>();
        caption.transform.SetParent(key.transform,false);
        caption.transform.localPosition=new Vector3(0,.022f,-.067f);
        caption.transform.localRotation=Quaternion.Euler(65,0,0);
        caption.text="Запис";caption.fontSize=42;caption.characterSize=.0035f;caption.anchor=TextAnchor.MiddleCenter;
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/HandsBench.unity");
    }
}
