using UnityEditor.SceneManagement;
using UnityEngine;

public static class TelemetryWorkshop
{
    public static void Build()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/HandsBench.unity");
        var panel=Object.FindFirstObjectByType<BenchPanel>();
        var network=panel.gameObject.AddComponent<CalibrationNetwork>();network.wizard=panel.wizard;
        var display=panel.gameObject.AddComponent<NetworkDisplay>();display.network=network; display.label=panel.connection;
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/TelemetryBench.unity");
    }
}
