using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class TelemetryProbe
{
    static double start;
    static int phase;
    static CalibrationWizard wizard;
    static CalibrationNetwork link;
    static TelemetryProbe() {EditorApplication.update+=Tick;}
    public static void Start()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        SessionState.SetBool("TelemetryProbe",true);EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if (!SessionState.GetBool("TelemetryProbe",false) || !EditorApplication.isPlaying || !Application.isPlaying) return;
        if (phase==0)
        {
            start=EditorApplication.timeSinceStartup;
            var go=new GameObject("Проба телеметрії"); wizard=go.AddComponent<CalibrationWizard>();link=go.AddComponent<CalibrationNetwork>();link.wizard=wizard;
            link.Changed+=()=>Debug.Log("PROBE HTTP "+link.status);
            phase=1;return;
        }
        if(EditorApplication.timeSinceStartup-start>30) {Finish(false,"timeout: "+link.status);return;}
        if(phase==1 && link.status!=null && link.status.StartsWith("DT-3"))
        {
            wizard.Record(50);wizard.mounted=true;wizard.armed=true;wizard.Record(43);
            wizard.Record(48);wizard.Record(101);wizard.Record(152);
            Debug.Log("PROBE wizard step="+wizard.step+" errors="+wizard.errors);
            phase=2;
        }
        if(phase==2 && link.status=="Звіт прийнято: 201")
        {
            phase=3;link.endpoint="http://127.0.0.1:1";link.StartCoroutine(link.Load());
        }
        if(phase==3 && link.status.StartsWith("Помилка з’єднання"))
            Finish(wizard.step==3 && wizard.errors==2,link.status);
    }
    static void Finish(bool ok,string message)
    {
        Debug.Log("PROBE RESULT "+ok+" "+message);
        SessionState.SetBool("TelemetryProbe",false);EditorApplication.Exit(ok?0:2);
    }
}
