using System;
using UnityEngine;
/// Something you can look at and use.
public class Usable : MonoBehaviour
{
    public string prompt = "Use";
    public float range = 2.3f;
    public bool on = true;
    public Transform cap;          // the bit that goes down when pressed
    public string sound = "button";
    public Action act;
    public float hold, prog; public Action<float> holding;   // keep it pressed for this many seconds
    float push; Vector3 home; BoxCollider zone;   // the box he has to look at; it is only there while there is something to do
    void Awake() { if (cap) home = cap.localPosition; foreach (var b in GetComponents<BoxCollider>()) if (b.isTrigger) zone = b; if (zone) zone.enabled = on && act != null; }
    public void Press() { push = 1; if (sound != "") Snd.At(sound, transform.position, Snd.Level(sound)); act?.Invoke(); }
    void Update() { if (zone && zone.enabled != (on && act != null)) zone.enabled = on && act != null; if (!cap || push <= 0) return; push = Mathf.Max(0, push - Time.deltaTime * 4); cap.localPosition = home + cap.localRotation * Vector3.up * (-.012f * cap.lossyScale.y * Mathf.Sin(push * Mathf.PI)); }
}
