using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/// First-person Sam. Keyboard and mouse, gamepad, or touch. He learns to jump, crouch and so on as endings are found.
public class Player : MonoBehaviour
{
    public static Player I;
    public Camera cam; CharacterController cc;
    public bool canMove, canLook, seated; public float eye = 1.64f, roll, speed = 3.3f, gravity = 1, lag; public string stepOverride;
    public float yaw, pitch; public Usable target; float bob, fall, stride, stillFor, dip, dipV, lean, air, wantJump, crouch, zoom, idle; int foot, jumps; Vector3 run, kick, safe; bool grounded = true;
    public float Still => stillFor; public bool Grounded => grounded; public bool Crouched => crouch > .5f; public bool Moved { get; private set; }
    public Vector2 autoMove; public bool auto, autoJump, autoCrouch, autoHold;   // the test pilot
    public static float Sens = 1, Fov = 70; public static bool Invert, Bob = true, Hold0 = true; bool hurry;
    public float Top { get; private set; } public float Drop => G0 * gravity; public Action fell; public Light torch; public bool TorchOn => torch && torch.enabled; bool torchWant;
    const float Tall = 1.7f, Small = .78f, G0 = 13;
    static bool Has(string u) => Endings.Unlocked(u);
    void Awake() { I = this; cc = GetComponent<CharacterController>(); cc.minMoveDistance = 0; Torch(); }
    void Torch() { var g = new GameObject("torch"); g.transform.SetParent(cam.transform, false); g.transform.localPosition = new Vector3(.18f, -.16f, .05f); torch = g.AddComponent<Light>(); torch.type = LightType.Spot; torch.spotAngle = 62; torch.innerSpotAngle = 14; torch.range = 19; torch.intensity = 38; torch.color = new Color(1, .95f, .84f); torch.shadows = Application.isMobilePlatform ? LightShadows.None : LightShadows.Soft; torch.enabled = false; }
    /// Hands and eyes adjust: a torch held against a white cupboard shouldn't burn a hole in the picture.
    void LateUpdate() { if (!TorchOn) return; float d = Physics.Raycast(cam.transform.position, cam.transform.forward, out var h, 7, ~0, QueryTriggerInteraction.Ignore) ? h.distance : 7; torch.intensity = Mathf.Lerp(torch.intensity, 38 * Mathf.Clamp(d * d / 28, .08f, 1), 1 - Mathf.Exp(-6 * Time.deltaTime)); }
    public void SetTorch(bool on) { if (torch.enabled == on) return; torch.enabled = on; Snd.Play("torch", .7f); }
    public void Put(Vector3 p, float y) { bool was = cc.enabled; cc.enabled = false; transform.position = p; yaw = y; pitch = 0; run = Vector3.zero; fall = 0; safe = p; cc.enabled = was || true; Physics.SyncTransforms(); }
    /// The same place in another lift.
    public void Shift(Transform from, Transform to) { crumbs.Clear(); var rel = Quaternion.Inverse(from.rotation) * (transform.position - from.position); float turn = to.eulerAngles.y - from.eulerAngles.y; cc.enabled = false; transform.position = to.position + to.rotation * rel; yaw += turn; safe = transform.position; cc.enabled = true; Physics.SyncTransforms(); }
    /// Where he has been standing lately, for getting out of corners.
    readonly List<Vector3> crumbs = new(); float crumbT; void Crumb(float dt) { if ((crumbT -= dt) > 0 || !grounded || ghost || !cc.enabled || !canMove || crumbs.Count > 0 && (crumbs[^1] - transform.position).sqrMagnitude < 1) return; crumbT = .5f; crumbs.Add(transform.position); if (crumbs.Count > 40) crumbs.RemoveAt(0); }
    public void Unstick() { if (!canMove) return; for (int i = crumbs.Count - 1; i >= 0; i--) if (i == 0 || (crumbs[i] - transform.position).magnitude > 2.5f) { var p = crumbs[i]; crumbs.RemoveRange(i, crumbs.Count - i); Put(p + Vector3.up * .05f, yaw); Hud.I.Blink(); return; } Put(safe + Vector3.up * .1f, yaw); Hud.I.Blink(); }
    public void Nudge(Vector3 by) { cc.enabled = false; transform.position += by; safe += by; cc.enabled = true; Physics.SyncTransforms(); }
    public void Free(bool f) { canMove = canLook = f; }

    // ---------- things in his hand ----------
    public Transform held; Vector3 heldAt; Quaternion heldR; float sway;
    public void Hold(Transform t, Vector3 at, Vector3 rot, float scale = 0) { held = t; heldAt = at; heldR = Quaternion.Euler(rot); if (!t) return; if (scale > 0) t.localScale = Vector3.one * scale; foreach (var r in t.GetComponentsInChildren<Renderer>()) { r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.BlendProbes; } foreach (var c in t.GetComponentsInChildren<Collider>()) c.enabled = false; }
    void Carry(float dt) { if (!held) return; var c = cam.transform; sway = Mathf.Lerp(sway, bob, dt * 6); float s = Mathf.Sin(stride / 1.55f * Mathf.PI); var p = c.TransformPoint(heldAt + new Vector3(s * .008f, -Mathf.Abs(s) * .012f, 0) * sway); held.position = Vector3.Lerp(held.position, p, 1 - Mathf.Exp(-26 * dt)); held.rotation = Quaternion.Slerp(held.rotation, c.rotation * heldR, 1 - Mathf.Exp(-16 * dt)); }

    // ---------- what he's asked to do, late if the headset is on ----------
    struct Wish { public float t; public Vector2 mv, look; public bool use, held, jump, crouch, run; }
    readonly Queue<Wish> late = new(); bool toggled;
    Wish Read(float dt)
    {
        var w = new Wish(); var k = Keyboard.current; var m = Mouse.current; var g = Gamepad.current;
        if (k != null) { if (k.wKey.isPressed || k.upArrowKey.isPressed) w.mv.y++; if (k.sKey.isPressed || k.downArrowKey.isPressed) w.mv.y--; if (k.aKey.isPressed || k.leftArrowKey.isPressed) w.mv.x--; if (k.dKey.isPressed || k.rightArrowKey.isPressed) w.mv.x++; w.use |= k.eKey.wasPressedThisFrame || k.fKey.wasPressedThisFrame; w.held |= k.eKey.isPressed || k.fKey.isPressed; w.jump |= k.spaceKey.wasPressedThisFrame; if (Hold0) w.run |= k.leftShiftKey.isPressed; else if (k.leftShiftKey.wasPressedThisFrame) hurry = !hurry; w.crouch |= k.cKey.isPressed || Application.platform != RuntimePlatform.WebGLPlayer && k.leftCtrlKey.isPressed; /* Ctrl and W together would close the browser tab */ if (k.tKey.wasPressedThisFrame) Lamp(); if (k.vKey.wasPressedThisFrame && Has("ghost")) Ghost = !Ghost; }
        if (m != null && Cursor.lockState == CursorLockMode.Locked) { w.look += Mouse1(m.delta.ReadValue()) * .075f; w.use |= m.leftButton.wasPressedThisFrame; w.held |= m.leftButton.isPressed; if (m.rightButton.wasPressedThisFrame) Lamp(); }
        if (g != null) { w.mv += g.leftStick.ReadValue(); var r = g.rightStick.ReadValue(); w.look += r * (r.magnitude * 170 * dt); w.use |= g.buttonWest.wasPressedThisFrame || g.rightTrigger.wasPressedThisFrame; w.held |= g.buttonWest.isPressed || g.rightTrigger.isPressed; w.jump |= g.buttonSouth.wasPressedThisFrame; if (g.leftStickButton.wasPressedThisFrame) hurry = !hurry; w.crouch |= g.buttonEast.isPressed; if (g.buttonNorth.wasPressedThisFrame) Lamp(); if (g.dpad.up.wasPressedThisFrame && Has("ghost")) Ghost = !Ghost; }
        if (w.mv.sqrMagnitude < .04f) hurry = false; w.run |= hurry; var t = Hud.I.touch; if (t) { w.mv += t.move; w.look += t.look; w.use |= t.TakeUse(); w.held |= t.held; w.jump |= t.TakeJump(); w.crouch |= t.crouch; w.run |= t.move.magnitude > .97f; }
        if (auto) { w.mv = autoMove; w.run = true; w.jump = autoJump; autoJump = false; w.crouch = autoCrouch; w.held = autoHold; }
        w.mv = Vector2.ClampMagnitude(w.mv, 1); w.t = Time.time; if (lag <= 0) { late.Clear(); return w; } late.Enqueue(w); var o = new Wish(); while (late.Count > 0 && late.Peek().t <= Time.time - lag) { var x = late.Dequeue(); o.mv = x.mv; o.look += x.look; o.use |= x.use; o.jump |= x.jump; o.crouch = x.crouch; o.held = x.held; } return o;
    }
    /// Some browsers now and then report that the mouse has jumped half a screen in one go. It hasn't.
    float swipe; Vector2 Mouse1(Vector2 d) { float n = d.magnitude; bool odd = Application.platform == RuntimePlatform.WebGLPlayer && n > 250 && n > 8 * swipe + 40; swipe = n; return odd ? Vector2.zero : d; }
    void Lamp() { if (!canLook) return; if (!Has("torch")) { Snd.Play("wrong", .25f); return; } SetTorch(!TorchOn); }
    bool ghost; public bool Ghost { get => ghost; set { ghost = value; cc.enabled = !value; gameObject.layer = 2; Hud.I.Toast("ghost", value ? "Walls: optional" : "Walls: back on", value ? "Space goes up. Crouch goes down." : "Mind your head."); } }

    void Update()
    {
        if (Hud.I.Blocking) { target = null; return; }
        float dt = Mathf.Min(Time.deltaTime, .05f); var w = Read(dt); if (canMove && w.mv.sqrMagnitude > .04f) { Moved = true; seated = false; }
        if (canLook) { yaw += w.look.x * Sens; pitch = Mathf.Clamp(pitch - w.look.y * Sens * (Invert ? -1 : 1), -86, 86); }
        // crouching: hold it, and he stays down while something is over his head
        bool down = w.crouch && canMove && (Has("crouch") || lag > 0); if (w.crouch && canMove && !Has("crouch") && !toggled) Game.I.story.Ducked(); toggled = w.crouch; if (!down && crouch > .02f && Physics.SphereCast(transform.position + Vector3.up * .3f, .22f, Vector3.up, out _, Tall - .5f, ~(1 << 2), QueryTriggerInteraction.Ignore)) down = true; if (down != Crouched && Mathf.Abs(crouch - (down ? 0 : 1)) < .05f) Snd.Play("crouch", .4f); crouch = Mathf.MoveTowards(crouch, down ? 1 : 0, dt * 6.5f); float cr = Mathf.SmoothStep(0, 1, crouch); if (cc.enabled) { cc.height = Mathf.Lerp(Tall, Small, cr); cc.center = new Vector3(0, cc.height / 2 + .02f, 0); }
        float top = speed * (w.run && !down ? 1.5f : 1) * Mathf.Lerp(1, .48f, cr); var want = canMove ? Quaternion.Euler(0, yaw, 0) * new Vector3(w.mv.x, 0, w.mv.y) * top : Vector3.zero; Top = top;
        if (ghost) { transform.position += (Quaternion.Euler(pitch, yaw, 0) * new Vector3(w.mv.x, 0, w.mv.y) + Vector3.up * ((Keyboard.current?.spaceKey.isPressed ?? false) ? 1 : down ? -1 : 0)) * (canMove ? 5.5f * dt : 0); grounded = true; run = Vector3.zero; bob = 0; }
        else if (cc.enabled)
        {
            float grip = (grounded ? 11 : gravity < .6f ? 2.4f : 3.6f) * (Preview.On("ice") && grounded ? .16f : 1); run = Vector3.MoveTowards(run, want, dt * grip * Mathf.Max(3.3f, speed)); float g = G0 * gravity * (Preview.On("moon") ? .22f : 1);
            if (w.jump && canMove) { if (Has("jump")) wantJump = .13f; else Game.I.story.Jumped(0); } wantJump -= dt; air = grounded ? 0 : air + dt;
            if (wantJump > 0 && canMove) { bool first = air < .12f && jumps == 0; if (first || Has("double") && jumps < 2) { jumps = first ? 1 : 2; fall = Mathf.Sqrt(2 * g * (gravity < .6f ? 1.15f : first ? .84f : .74f)); wantJump = 0; air = 1; grounded = false; Snd.Play("jump", .55f, first ? 1 : 1.18f); dipV += .5f; Game.I.story.Jumped(jumps); if (stepOverride == "hoof" || Preview.On("horse")) Snd.Play("neigh", .5f); } }
            fall -= g * dt; if (grounded && fall < 0) fall = -2.2f; bool was = grounded; float hit = fall; var fl = cc.Move((run + Vector3.up * Mathf.Max(fall, -42)) * dt); grounded = (fl & CollisionFlags.Below) != 0 || cc.isGrounded; if ((fl & CollisionFlags.Above) != 0 && fall > 0) fall = 0;
            if (grounded) { jumps = 0; if (!was && hit < -3.2f) { dipV -= Mathf.Min(1.9f, -hit * .16f); Snd.Play("land", Mathf.Clamp01(-hit / 11)); Step(.35f); } var back = transform.position - run.normalized * .5f; safe = Physics.Raycast(back + Vector3.up * .3f, Vector3.down, .8f, ~(1 << 2), QueryTriggerInteraction.Ignore) ? back : transform.position; } else if (was && fall < 0 && jumps == 0) fall = -.5f;
            if (transform.position.y < safe.y - 9 && Game.I.Here && !noNet) { var at = safe; Put(at + Vector3.up * .3f, yaw); safe = at; Hud.I.Blink(); fell?.Invoke(); }
        }
        Crumb(dt); stillFor = want.sqrMagnitude > .1f || w.look.sqrMagnitude > 3 ? 0 : stillFor + dt;
        // the head: a step, a landing, a lean into a sidestep
        float v = cc.enabled ? new Vector3(cc.velocity.x, 0, cc.velocity.z).magnitude : 0; bool hoof = stepOverride == "hoof" || Preview.On("horse"); if (canMove && v > .4f && grounded) { stride += v * dt; float len = hoof ? .62f : Crouched ? 1.1f : 1.55f; if (stride > len) { stride -= len; Step(Crouched ? .2f : .46f); } bob = Mathf.Lerp(bob, 1, dt * 6); } else bob = Mathf.Lerp(bob, 0, dt * 6);
        dipV += (-dip * 150 - dipV * 17) * dt; dip = Mathf.Clamp(dip + dipV * dt, -.28f, .12f); lean = Mathf.Lerp(lean, canMove ? -w.mv.x * Mathf.Clamp01(v / 3) * .8f : 0, dt * 6); zoom = Mathf.Lerp(zoom, canMove && w.run && v > speed * 1.2f ? 4 : 0, dt * 4); idle += dt;
        float ph = stride / 1.55f * Mathf.PI * (hoof ? 2.5f : 1), b = Bob ? bob : 0, e = Mathf.Lerp(seated ? Mathf.Min(eye, 1.18f) : eye, .62f, cr); if (hoof && stepOverride == null) e += .22f; sit = Mathf.MoveTowards(sit, seated ? 1.18f : e, dt * (seated ? 9 : 1.1f)); if (!seated && sit > e - .01f || crouch > 0 || Mathf.Abs(sit - e) > .9f) sit = e; if (!canMove && !seated) sit = e;
        cam.transform.SetPositionAndRotation(transform.position + Vector3.up * (sit + Mathf.Sin(ph) * .022f * b * (hoof ? 2.6f : 1) + dip) + Quaternion.Euler(0, yaw, 0) * new Vector3(Mathf.Cos(ph * .5f) * .012f * b, 0, 0) + kick, Quaternion.Euler(pitch - dip * 14 + Mathf.Sin(idle * .7f) * .08f, yaw, roll + (Bob ? lean : 0)));
        if (wide) cam.fieldOfView = Fov + (Bob ? zoom : 0); Carry(dt); Aim(w, dt);
    }
    float sit = 1.18f; [NonSerialized] public bool wide = true, noNet;   // wide: his own field of view. noNet: falling is the point
    void Step(float vol) { Snd.At("step_" + ((string.IsNullOrEmpty(stepOverride) ? null : stepOverride) ?? (Preview.On("horse") ? "hoof" : Under ?? (string.IsNullOrEmpty(Game.I.Here?.step) ? "carpet" : Game.I.Here.step))) + (foot = (foot + UnityEngine.Random.Range(1, 6)) % 6), transform.position, vol, UnityEngine.Random.Range(.93f, 1.07f)).spatialBlend = 0; if (Preview.On("confetti")) Game.I.fx.Confetti(transform.position + Vector3.up * .1f, 14); }
    /// Some things sound like themselves whatever room they are in.
    string Under => Physics.Raycast(transform.position + Vector3.up * .3f, Vector3.down, out var h, .6f, ~(1 << 2), QueryTriggerInteraction.Ignore) && h.collider.transform.root.name == "Sand" && h.collider.name.Contains("sand") ? "sand" : null;
    void Aim(Wish w, float dt)
    {
        var was = target; target = null; if (canLook)
        {
            var o = cam.transform.position; var f = cam.transform.forward; const int mask = ~(1 << 2); Usable Look(RaycastHit h) { var u = h.collider.GetComponentInParent<Usable>(); return u && u.on && u.act != null && h.distance < u.range ? u : null; }
            if (Physics.Raycast(o, f, out var a, 6, mask, QueryTriggerInteraction.Collide)) target = Look(a); if (!target && Physics.SphereCast(o, .09f, f, out var s, 5, mask, QueryTriggerInteraction.Collide)) target = Look(s);
        }
        if (was && was != target) was.prog = 0; if (target && target.hold > 0) { if (w.held) { target.prog += dt / (Nigel.Fast ? .4f : target.hold); target.holding?.Invoke(target.prog); if (target.prog >= 1) { target.prog = 0; target.Press(); } } else if (target.prog > 0) { target.prog = 0; target.holding?.Invoke(0); } }
        Hud.I.Prompt(target); if (w.use && target && target.hold <= 0) target.Press();
    }
}
/// The page nobody has tested.
public static class Preview
{
    public static readonly (string id, string name, string note)[] All = {
        ("moon", "Low gravity", "Uses 78% less falling."), ("horse", "Horse mode", "Sam is a horse. All key details are preserved."), ("mini", "Nigel Mini", "Smaller. Faster. Nearly."), ("clips", "Light stationery", "A few paperclips. It says a few."), ("ice", "Reduced friction", "Every department has asked for less friction."), ("confetti", "Celebrate every step", "You’re doing great. You’re doing great."), ("onebit", "One-bit vision", "Runs on a toaster."), ("tall", "Bigger context", "Sam can see over things.") };
    static readonly HashSet<string> on = new(); static bool read;
    public static bool On(string id) { if (Autopilot.On) return false; if (!read) { read = true; foreach (var a in All) if (PlayerPrefs.GetInt("pv." + a.id, 0) > 0) on.Add(a.id); } return on.Contains(id) && Endings.Unlocked("preview"); }
    public static void Set(string id, bool v) { On(id); if (v) on.Add(id); else on.Remove(id); PlayerPrefs.SetInt("pv." + id, v ? 1 : 0); }
    public static void Reset() { foreach (var a in All) Set(a.id, false); }
}
