using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.XR.Interaction.Toolkit.UI;

public static class SpatialWorkshop
{
    static Font font;
    static RectTransform Element(Transform parent,string name,float x,float y,float width,float height)
    {
        var obj=new GameObject(name,typeof(RectTransform)); var rect=obj.GetComponent<RectTransform>();
        rect.SetParent(parent,false); rect.sizeDelta=new Vector2(width,height);rect.anchoredPosition=new Vector2(x,y);return rect;
    }
    static Image Fill(RectTransform r,Color color)
    { var img=r.gameObject.AddComponent<Image>();img.color=color;return img; }
    static Text Label(RectTransform parent,string content,float x,float y,float w,float h,int size=23)
    {
        var rect=Element(parent,content,x,y,w,h);var text=rect.gameObject.AddComponent<Text>();
        text.font=font;text.text=content;text.fontSize=size;text.alignment=TextAnchor.MiddleCenter;text.color=Color.white;text.raycastTarget=false;
        return text;
    }
    static Button Key(RectTransform parent,string name,float x,float y)
    {
        var rect=Element(parent,name,x,y,165,50);
        var img=Fill(rect,new Color(.11f,.40f,.47f));var button=rect.gameObject.AddComponent<Button>();button.targetGraphic=img;
        Label(rect,name,0,0,160,46);return button;
    }
    public static void Build()
    {
        var scene=EditorSceneManager.OpenScene("Assets/Scenes/ControllerBench.unity");
        if (!Object.FindFirstObjectByType<EventSystem>()) new GameObject("XR UI",typeof(EventSystem),typeof(XRUIInputModule));
        var root=new GameObject("Calibration desk");
        var view=root.AddComponent<BenchPanel>();view.wizard=root.AddComponent<CalibrationWizard>();view.socket=Object.FindFirstObjectByType<SensorSocket>();
        font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var canvas=new GameObject("Calibration form",typeof(RectTransform),typeof(Canvas),typeof(TrackedDeviceGraphicRaycaster));
        view.panel=canvas;var rect=canvas.GetComponent<RectTransform>();rect.sizeDelta=new Vector2(580,440);
        rect.localScale=Vector3.one*.0012f; rect.position=new Vector3(0,1.27f,.18f);
        canvas.GetComponent<Canvas>().renderMode=RenderMode.WorldSpace; Fill(rect,new Color(.055f,.12f,.16f));
        Label(rect,"Оптичний стенд · DT-3",0,188,540,48,32);
        view.counter=Label(rect,"Еталон",0,137,540,38);view.feedback=Label(rect,"Стан",0,-125,550,45,19);
        view.connection=Label(rect,"",0,-184,550,52,17);
        var toggle=Element(rect,"Живлення",-195,70,48,48);
        var background=Fill(toggle,Color.gray); view.power=toggle.gameObject.AddComponent<Toggle>();
        view.power.targetGraphic=background;view.power.graphic=Fill(Element(toggle,"Контакт",0,0,28,28),Color.green);view.power.isOn=false;
        Label(rect,"Увімк.",-124,70,90,42);
        var field=Element(rect,"Відлік",125,70,152,46);var fieldBack=Fill(field,new Color(.18f,.28f,.33f));
        view.reading=field.gameObject.AddComponent<InputField>();view.reading.targetGraphic=fieldBack;
        view.reading.textComponent=Label(field,"50",0,0,140,42);view.reading.contentType=InputField.ContentType.DecimalNumber;view.reading.text="50";
        var track=Element(rect,"Шкала",0,9,420,24);Fill(track,new Color(.23f,.33f,.39f));
        var handle=Element(track,"Повзунок",0,0,28,42);var thumb=Fill(handle,new Color(.98f,.56f,.2f));
        view.ruler=track.gameObject.AddComponent<Slider>();view.ruler.handleRect=handle;view.ruler.targetGraphic=thumb;view.ruler.minValue=40;view.ruler.maxValue=160;view.ruler.wholeNumbers=true;view.ruler.value=50;
        UnityEventTools.AddPersistentListener(Key(rect,"Зберегти",-110,-65).onClick,view.Save);
        UnityEventTools.AddPersistentListener(Key(rect,"Скинути",110,-65).onClick,view.ResetForm);
        var info=Element(rect,"Картка датчика",0,252,550,55);Fill(info,new Color(.15f,.29f,.31f));
        Label(info,"DT-3   Оптичний датчик   Допуск ±2 мм",0,0,540,48,22);view.card=info.gameObject;
        EditorSceneManager.SaveScene(scene,"Assets/Scenes/SpatialForm.unity");
    }
}
