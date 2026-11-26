using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class SensorSocket : XRSocketInteractor
{
    public XRGrabInteractable sensor;
    public Renderer indicator;
    public override bool CanSelect(IXRSelectInteractable item)
    {
        return ReferenceEquals(item,sensor) && base.CanSelect(item);
    }
    public override bool CanHover(IXRHoverInteractable item)
    {
        return ReferenceEquals(item,sensor) && base.CanHover(item);
    }
    protected override void Awake()
    {
        base.Awake();
        selectEntered.AddListener(_ => SetIndicator(true));
        selectExited.AddListener(_ => SetIndicator(false));
    }
    void SetIndicator(bool mounted)
    {
        if (indicator) indicator.material.color = mounted ? Color.green : Color.gray;
        Debug.Log(mounted ? "Sensor locked" : "Sensor released");
    }
}
