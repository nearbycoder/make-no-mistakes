using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using T = UnityEngine.InputSystem.EnhancedTouch.Touch;
/// Left thumb walks, right thumb looks, tap or the button uses.
public class TouchPad : MonoBehaviour
{
    public Vector2 move, look; public RectTransform ring, knob; int mv = -1, lk = -1; Vector2 from; bool use; float downAt, moved;
    void OnEnable() { EnhancedTouchSupport.Enable(); }
    void OnDisable() { EnhancedTouchSupport.Disable(); held = use = jump = false; move = look = Vector2.zero; mv = lk = -1; }   // a thumb that was down when the menu opened is not still down
    public void Use() { use = true; }
    public bool held, crouch; bool jump; public void Jump() => jump = true; public bool TakeJump() { var j = jump; jump = false; return j; }
    public bool TakeUse() { var u = use; use = false; return u; }
    void Update()
    {
        look = Vector2.zero; bool a = false, b = false; float r = Screen.height * .11f, s = 210f / Screen.height;
        if (!Hud.I.Blocking) foreach (var t in T.activeTouches)
        {
            if (t.phase == UnityEngine.InputSystem.TouchPhase.Began) { if (UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject(t.touchId)) continue; if (t.screenPosition.x < Screen.width * .42f) { mv = t.touchId; from = t.screenPosition; } else { lk = t.touchId; downAt = Time.unscaledTime; moved = 0; } }
            if (t.touchId == mv) { a = !t.ended; move = Vector2.ClampMagnitude((t.screenPosition - from) / r, 1); }
            if (t.touchId == lk) { b = !t.ended; look += t.delta * s; moved += t.delta.magnitude; if (t.ended && Time.unscaledTime - downAt < .25f && moved < Screen.height * .015f) use = true; }
        }
        if (!a) { mv = -1; move = Vector2.zero; } if (!b) lk = -1;
        ring.gameObject.SetActive(a); if (a) { ring.position = from; knob.position = from + move * r; }
    }
}
