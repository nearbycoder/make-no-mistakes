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
    float push; Vector3 home;
    void Awake() { if (cap) home = cap.localPosition; }
    public void Press() { push = 1; if (sound != "") Snd.At(sound, transform.position, 1); act?.Invoke(); }
    void Update() { if (!cap || push <= 0) return; push = Mathf.Max(0, push - Time.deltaTime * 4); cap.localPosition = home + cap.localRotation * Vector3.up * (-.012f * cap.lossyScale.y * Mathf.Sin(push * Mathf.PI)); }
}
