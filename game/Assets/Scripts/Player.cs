using UnityEngine;
using UnityEngine.InputSystem;
/// First-person Sam. Keyboard and mouse, gamepad, or touch.
public class Player : MonoBehaviour
{
    public static Player I;
    public Camera cam; CharacterController cc;
    public bool canMove, canLook; public float eye = 1.64f, roll, speed = 3.3f; public string stepOverride;
    public float yaw, pitch; public Usable target; float bob, fall, stride, stillFor; int foot;
    public float Still => stillFor;
    public Vector2 autoMove; public bool auto;   // the test pilot
    public static float Sens = 1; public static bool Invert;
    Vector3 kick, safe;
    void Awake() { I = this; cc = GetComponent<CharacterController>(); cc.minMoveDistance = 0; }
    public void Put(Vector3 p, float y) { cc.enabled = false; transform.position = p; yaw = y; pitch = 0; cc.enabled = true; Physics.SyncTransforms(); }
    public void Free(bool f) { canMove = canLook = f; }
    public void Gravity(bool g) { floaty = !g; }
    bool floaty;
    void Update()
    {
        if (Hud.I.Blocking) { target = null; return; }
        float dt = Time.deltaTime; Vector2 mv = Vector2.zero, look = Vector2.zero; bool use = false, jump = false, run = false;
        var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
        if (k != null) { if (k.wKey.isPressed || k.upArrowKey.isPressed) mv.y++; if (k.sKey.isPressed || k.downArrowKey.isPressed) mv.y--; if (k.aKey.isPressed || k.leftArrowKey.isPressed) mv.x--; if (k.dKey.isPressed || k.rightArrowKey.isPressed) mv.x++; use |= k.eKey.wasPressedThisFrame || k.fKey.wasPressedThisFrame; jump |= k.spaceKey.wasPressedThisFrame; run |= k.leftShiftKey.isPressed; }
        if (m != null && Cursor.lockState == CursorLockMode.Locked) { look += m.delta.ReadValue() * .075f; use |= m.leftButton.wasPressedThisFrame; }
        if (g != null) { mv += g.leftStick.ReadValue(); var r = g.rightStick.ReadValue(); look += r * r.magnitude * 170 * dt; use |= g.buttonSouth.wasPressedThisFrame || g.buttonWest.wasPressedThisFrame; run |= g.leftStickButton.isPressed; }
        if (Hud.I.touch) { mv += Hud.I.touch.move; look += Hud.I.touch.look; use |= Hud.I.touch.TakeUse(); }
        if (auto) { mv = autoMove; run = true; }
        mv = Vector2.ClampMagnitude(mv, 1);
        if (canLook) { yaw += look.x * Sens; pitch = Mathf.Clamp(pitch - look.y * Sens * (Invert ? -1 : 1), -84, 84); }
        var dir = canMove ? Quaternion.Euler(0, yaw, 0) * new Vector3(mv.x, 0, mv.y) * speed * (run ? 1.45f : 1) : Vector3.zero;
        if (cc.enabled) { fall = cc.isGrounded ? -2 : fall - 13 * dt; if (floaty) fall = 0; cc.Move((dir + Vector3.up * Mathf.Max(fall, -40)) * dt); }
        if (cc.isGrounded) safe = transform.position; else if (transform.position.y < safe.y - 9 && Game.I.Here && Game.I.Here.name != "Shaft") { fall = 0; Put(safe + Vector3.up * .3f - dir.normalized * .6f, yaw); }
        stillFor = dir.sqrMagnitude > .1f || look.sqrMagnitude > 3 ? 0 : stillFor + dt;
        float v = new Vector3(cc.velocity.x, 0, cc.velocity.z).magnitude;
        if (canMove && v > .4f && cc.isGrounded) { stride += v * dt; if (stride > (stepOverride == "hoof" ? .62f : 1.55f)) { stride = 0; Snd.At("step_" + (stepOverride ?? Game.I.Here?.step ?? "carpet") + (foot++ % 4), transform.position, .75f, Random.Range(.93f, 1.07f)).spatialBlend = 0; } bob = Mathf.Lerp(bob, 1, dt * 6); } else bob = Mathf.Lerp(bob, 0, dt * 6);
        float ph = stride / 1.55f * Mathf.PI; if (stepOverride == "hoof") ph *= 2.5f;
        cam.transform.SetPositionAndRotation(transform.position + new Vector3(0, eye + Mathf.Sin(ph) * .022f * bob * (stepOverride == "hoof" ? 2.6f : 1), 0) + kick, Quaternion.Euler(pitch, yaw, roll));
        if (jump && canMove) Game.I.story.Jumped();
        // what are we looking at?
        target = null;
        if (canLook && Physics.Raycast(cam.transform.position, cam.transform.forward, out var h, 5, ~(1 << 2), QueryTriggerInteraction.Collide)) { var u = h.collider.GetComponentInParent<Usable>(); if (u && u.on && u.act != null && h.distance < u.range) target = u; }
        Hud.I.Prompt(target ? target.prompt : null);
        if (use && target) target.Press();
    }
}
