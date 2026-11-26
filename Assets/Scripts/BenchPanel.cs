using System.Globalization;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.UI;

public class BenchPanel : MonoBehaviour
{
    public CalibrationWizard wizard;
    public SensorSocket socket;
    public GameObject card;
    public Text feedback, counter, connection;
    public Slider ruler;
    public InputField reading;
    public Toggle power;
    public GameObject panel;
    InputAction menu;
    bool visible=true;
    void Start()
    {
        menu=new InputAction("Panel",InputActionType.Button,"<XRController>{LeftHand}/menuButton");
        menu.AddBinding("<Keyboard>/m"); menu.performed+=_=>TogglePanel(); menu.Enable();
        socket.sensor.hoverEntered.AddListener(_=>card.SetActive(true));
        socket.sensor.hoverExited.AddListener(_=>card.SetActive(false));
        power.onValueChanged.AddListener(value=>wizard.armed=value);
        ruler.onValueChanged.AddListener(value=>reading.text=value.ToString("F0",CultureInfo.InvariantCulture));
        card.SetActive(false);
    }
    public void TogglePanel() { visible=!visible; panel.SetActive(visible); }
    public void Save()
    {
        if (!float.TryParse(reading.text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out var value)) value=float.NaN;
        wizard.mounted=socket.hasSelection; wizard.Record(value);
    }
    public void ResetForm()
    {
        wizard.ResetRun();power.isOn=false;ruler.value=50;reading.text="50";
    }
    void Update()
    {
        feedback.text=wizard.message;
        counter.text=wizard.step==3?"Калібрування завершено":$"Вимір {wizard.step+1} з 3    Еталон {wizard.config.distances[wizard.step]} мм";
    }
    void OnDestroy() { menu?.Dispose(); }
}
