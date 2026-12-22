using UnityEngine;
/// Swings or slides. Starts shut unless told otherwise.
public class Door : MonoBehaviour
{
    public float angle = 100, seconds = .9f;
    public Vector3 slide;
    public bool open, quiet, auto;   // auto: opens when you walk up to it
    bool locked; public void Lock() { locked = true; auto = false; Set(false); }
    public string openSound = "door_open", shutSound = "door_close";
    Vector3 p0; Quaternion r0; float t;
    Vector3 Mid; void Awake() { Mid = transform.TransformPoint(.54f, 0, 0); p0 = transform.localPosition; r0 = transform.localRotation; t = open ? 1 : 0; Pose(); }
    public void Set(bool o) { if (open == o) return; open = o; if (!quiet) Snd.At(o ? openSound : shutSound, transform.position + Vector3.up, soft ? .38f : .85f); }
    [System.NonSerialized] public bool soft;
    void Update() { if (auto && !locked && Game.I && Game.I.player.enabled) { float d = Vector3.Distance(Game.I.player.transform.position, Mid); if (d < 2) Set(true); else if (d > 3.4f) Set(false); } float to = open ? 1 : 0; if (t == to) return; t = Mathf.MoveTowards(t, to, Time.deltaTime / seconds); Pose(); }
    void Pose() { float k = Mathf.SmoothStep(0, 1, t); transform.localPosition = p0 + slide * k; transform.localRotation = r0 * Quaternion.Euler(0, angle * k * (slide == Vector3.zero ? 1 : 0), 0); if (cols == null) cols = GetComponentsInChildren<Collider>(true); foreach (var c in cols) if (!c.isTrigger) c.enabled = t < .3f; }
    Collider[] cols;
}
