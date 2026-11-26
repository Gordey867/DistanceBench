using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class CalibrationNetwork : MonoBehaviour
{
    public CalibrationWizard wizard;
    public string endpoint = "http://127.0.0.1:18765";
    public string status { get; private set; }
    public event Action Changed;
    void Start()
    {
        wizard.Completed += Submit;
        StartCoroutine(Load());
    }
    void OnDestroy() { if (wizard) wizard.Completed -= Submit; }
    void Show(string text) { status = text; Debug.Log(text); Changed?.Invoke(); }
    public IEnumerator Load()
    {
        Show("Завантаження параметрів");
        using var req = UnityWebRequest.Get(endpoint + "/sensor-config");
        req.timeout = 5;
        yield return req.SendWebRequest();
        if (req.result != UnityWebRequest.Result.Success) { Show("Помилка з’єднання: " + req.error); yield break; }
        var cfg = JsonUtility.FromJson<SensorConfig>(req.downloadHandler.text);
        if (cfg == null || cfg.distances == null || cfg.distances.Length!=3 || cfg.tolerance<0)
        { Show("Некоректна конфігурація"); yield break; }
        wizard.config = cfg; wizard.ResetRun();
        Show(cfg.sensor + " | " + string.Join(" / ",cfg.distances) + " мм | ±" + cfg.tolerance + " мм");
    }
    void Submit(CalibrationRun run) { StartCoroutine(Post(run)); }
    public IEnumerator Post(CalibrationRun run)
    {
        Show("Надсилання звіту");
        using var req = new UnityWebRequest(endpoint + "/calibration-runs","POST");
        req.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(JsonUtility.ToJson(run)));
        req.downloadHandler = new DownloadHandlerBuffer();
        req.SetRequestHeader("Content-Type","application/json"); req.timeout = 5;
        yield return req.SendWebRequest();
        Show(req.result == UnityWebRequest.Result.Success ? "Звіт прийнято: " + req.responseCode : "Помилка надсилання: " + req.error);
    }
}
