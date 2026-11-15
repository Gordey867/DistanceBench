using UnityEditor.SceneManagement;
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
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/HandsBench.unity");
    }
}
