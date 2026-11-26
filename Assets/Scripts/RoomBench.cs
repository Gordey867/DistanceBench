using System;
using System.Collections.Generic;
using Meta.XR.MRUtilityKit;
using UnityEngine;

public class RoomBench : MonoBehaviour
{
    public Transform instrument;
    public GameObject card;
    const string AnchorKey="DistanceBench.CardAnchor";
    bool placed;
    void Start()
    {
        var label = card.GetComponent<TextMesh>();
        label.color = Color.white;
        var background = GameObject.CreatePrimitive(PrimitiveType.Cube);
        background.name = "Тло картки";
        Destroy(background.GetComponent<Collider>());
        background.transform.SetParent(card.transform, false);
        background.transform.localPosition = new Vector3(0, 0, .004f);
        background.transform.localScale = new Vector3(.26f, .065f, .005f);
        background.GetComponent<Renderer>().sharedMaterial = instrument.GetComponentInChildren<Renderer>().sharedMaterial;
        instrument.gameObject.SetActive(false); card.SetActive(false);
        MRUK.Instance.RegisterSceneLoadedCallback(Place);
    }
    void OnDestroy()
    {
        if (MRUK.Instance) MRUK.Instance.SceneLoadedEvent.RemoveListener(Place);
    }
    void Place()
    {
        if (placed) return;
        var room=MRUK.Instance.GetCurrentRoom();
        if (!room) return;
        MRUKAnchor table=null;
        foreach (var anchor in room.Anchors)
        {
            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE)) table=anchor;
            if (anchor.HasAnyLabel(MRUKAnchor.SceneLabels.TABLE|MRUKAnchor.SceneLabels.FLOOR|MRUKAnchor.SceneLabels.WALL_FACE))
                Debug.Log("Scene plane: "+anchor.Label+" "+anchor.transform.position);
        }
        if (!table) { Debug.LogWarning("Кімната не містить стола"); return; }
        Vector3 top=table.transform.position;
        if (table.VolumeBounds.HasValue)
        {
            var box=table.VolumeBounds.Value;
            top=table.GetAnchorCenter(); float height=float.NegativeInfinity;
            foreach (float x in new[]{box.min.x,box.max.x}) foreach(float y in new[]{box.min.y,box.max.y}) foreach(float z in new[]{box.min.z,box.max.z})
                height=Mathf.Max(height,table.transform.TransformPoint(new Vector3(x,y,z)).y);
            top.y=height;
        }
        else if (table.PlaneRect.HasValue) top=table.transform.TransformPoint((Vector3)table.PlaneRect.Value.center);
        instrument.position=top+Vector3.up*.052f;instrument.gameObject.SetActive(true);placed=true;
        PlaceCard(instrument.position+Vector3.up*.15f);
    }
    async void PlaceCard(Vector3 start)
    {
        var stored=PlayerPrefs.GetString(AnchorKey,"");
        if (Guid.TryParse(stored,out Guid id))
        {
            var anchors=new List<OVRSpatialAnchor.UnboundAnchor>();
            var fetch=await OVRSpatialAnchor.LoadUnboundAnchorsAsync(new[]{id},anchors);
            if (!this) return;
            if (!fetch.Success || anchors.Count==0) {Debug.LogWarning("Якір не знайдено: "+id);return;}
            var saved=anchors[0];
            if (!saved.Localized && !await saved.LocalizeAsync(10)) {Debug.LogWarning("Не вдалося локалізувати якір");return;}
            if (!this || !saved.TryGetPose(out var pose)) return;
            card.transform.SetPositionAndRotation(pose.position,pose.rotation);card.SetActive(true);
            saved.BindTo(card.AddComponent<OVRSpatialAnchor>());
            Debug.Log("Restored card anchor "+id+" at "+pose.position);
            return;
        }
        card.transform.position=start;card.SetActive(true);
        var anchor=card.AddComponent<OVRSpatialAnchor>();
        if (!await anchor.WhenCreatedAsync() || !this) {Debug.LogWarning("Не вдалося створити якір"); return;}
        var save=await anchor.SaveAnchorAsync();
        if (!this || !save.Success) {Debug.LogWarning("Не вдалося зберегти якір"); return;}
        PlayerPrefs.SetString(AnchorKey,anchor.Uuid.ToString());PlayerPrefs.Save();
        Debug.Log("Saved card anchor "+anchor.Uuid+" at "+card.transform.position);
    }
}
