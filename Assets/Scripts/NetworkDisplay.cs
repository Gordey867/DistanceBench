using UnityEngine;
using UnityEngine.UI;

public class NetworkDisplay : MonoBehaviour
{
    public CalibrationNetwork network;
    public Text label;
    void OnEnable() { network.Changed += Refresh; }
    void OnDisable() { network.Changed -= Refresh; }
    void Refresh() { label.text=network.status; }
}
