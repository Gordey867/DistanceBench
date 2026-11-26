using System;
using UnityEngine;

[Serializable]
public class SensorConfig
{
    public string sensor = "DT-3";
    public int[] distances = {50, 100, 150};
    public int tolerance = 2;
}

[Serializable]
public class CalibrationRun
{
    public string session;
    public float duration;
    public int errors;
    public float[] readings;
}

public class CalibrationWizard : MonoBehaviour
{
    public SensorConfig config = new SensorConfig();
    public int step { get; private set; }
    public int errors { get; private set; }
    public bool mounted;
    public bool armed;
    public string message { get; private set; }
    public event Action<CalibrationRun> Completed;
    float started;
    float[] readings;
    string session;
    void Awake() { ResetRun(); }

    public void ResetRun()
    {
        step = 0;
        errors = 0;
        armed = false;
        started = Time.realtimeSinceStartup;
        readings = new float[config.distances.Length];
        session = Guid.NewGuid().ToString();
        message = "Установіть датчик у гніздо та ввімкніть вимірювання";
    }
    public void Record(float millimetres)
    {
        if (step == readings.Length) return;
        if (!mounted || !armed) { errors++; message = "Перевірте гніздо та перемикач"; return; }
        if (float.IsNaN(millimetres) || Mathf.Abs(millimetres-config.distances[step]) > config.tolerance)
        {
            errors++; message = "Поза допуском. Повторіть вимірювання"; return;
        }
        readings[step++] = millimetres;
        if (step < readings.Length) { message = "Наступна позиція: " + config.distances[step] + " мм"; return; }
        message = "Три виміри збережено";
        Completed?.Invoke(new CalibrationRun { session=session, duration=Time.realtimeSinceStartup-started, errors=errors, readings=(float[])readings.Clone() });
    }
}
