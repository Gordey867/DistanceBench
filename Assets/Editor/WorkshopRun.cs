using System;
using System.IO;
using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class WorkshopRun
{
    static float started;
    static bool captured;
    static WorkshopRun() { EditorApplication.update += Update; }
    public static void Start()
    {
        WorkshopBuilder.Build();
        SessionState.SetBool("DistanceBench.verify",true);
        EditorApplication.ExecuteMenuItem("Window/General/Game");
        EditorApplication.EnterPlaymode();
    }
    static void Update()
    {
        if (!SessionState.GetBool("DistanceBench.verify",false) || !EditorApplication.isPlaying || EditorApplication.isPaused) return;
        var target = UnityEngine.Object.FindFirstObjectByType<BenchTarget>();
        if (!target) return;
        if (started==0) started=Time.time;
        float elapsed=Time.time-started;
        target.drivenAxis=elapsed>1 && elapsed<8 ? 1 : 0;
        if (elapsed>8 && !captured)
        {
            captured=true;
            string work = Path.GetFullPath(Path.Combine(Application.dataPath,"../.."));
            ScreenCapture.CaptureScreenshot(Path.Combine(work,"workshop-game.png"));
            float x=target.transform.position.x;
            bool pass=target.gates>0 && target.contacts>=2 && x>0.24f && x<0.29f;
            File.WriteAllText(Path.Combine(work,"physics-result.txt"),$"Unity {Application.unityVersion}\nPlay Mode, elapsed {elapsed:F2} s\ntarget x={x:F4} m, y={target.transform.position.y:F4} m\ncontacts={target.contacts}, trigger entries={target.gates}\ncheck={pass}\n");
        }
        if (elapsed>10)
        {
            SessionState.SetBool("DistanceBench.verify",false);
            EditorApplication.Exit(0);
        }
    }
}
