using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
/// Everything between the camera and your eyes: exposure, tint, and how many pixels Nigel can afford.
public class Look : MonoBehaviour
{
    public Volume volume; ColorAdjustments col; Bloom bloom; ChromaticAberration ca; Vignette vig; FilmGrain grain; DepthOfField dof;
    public float exposure, target, zone, rate = 1.5f, aberration; public Color tint = Color.white, tintTo = Color.white; public float saturation, satTo;
    float baseScale = 1; UniversalRenderPipelineAsset rp;
    void Awake()
    {
        slowGpu = float.Parse(Autopilot.Val("-slowgpu", "0")); slowCpu = float.Parse(Autopilot.Val("-slowcpu", "0"));
        var p = volume.profile; p.TryGet(out col); p.TryGet(out bloom); p.TryGet(out ca); p.TryGet(out vig); p.TryGet(out grain); p.TryGet(out dof);
        Pipe();
    }
    static readonly System.Collections.Generic.Dictionary<UniversalRenderPipelineAsset, float> saved = new(); static float fit = 1;
    void Pipe() { rp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (!rp) return; if (!saved.TryGetValue(rp, out baseScale)) saved[rp] = baseScale = rp.renderScale; Pixels(pix); }   // Low and High each have their own
    public static bool Smooth = true; public static bool Calm; public static float Bright;   // for people who would rather the picture kept still
    float blur, blurTo; public void Blur(bool on) => blurTo = on ? 1 : 0;
    float pix = 1; public void Pixels(float f) { if (!rp) return; pix = f; rp.renderScale = Mathf.Max(.1f, baseScale * f * (f < .9f ? 1 : fit)); rp.upscalingFilter = f < .9f ? UpscalingFilterSelection.Point : UpscalingFilterSelection.Auto; }
    void OnDestroy() { Pixels(1); }
    public void Snap() { exposure = target; tint = tintTo; saturation = satTo; }
    // Fewer pixels when the machine can't keep up, and more again when it can. If fewer pixels didn't help, the pixels weren't the problem: put them back.
    static readonly float[] Steps = { 1, .86f, .74f, .62f }; static int step, floor; static bool useless; static float rose = -99, gaveUp; float sum, calm, before; int seen, from; bool trying;
    void Fit(int to) { step = to; fit = Steps[to]; Pixels(pix); sum = 0; seen = 0; calm = 0; Debug.Log($"picture at {fit * 100:0}%"); }
    // for tests: -slowgpu 34 behaves like a graphics card that needs 34 ms for a whole picture, -slowcpu 34 like a processor that needs that whatever the picture
    static float slowGpu, slowCpu;
    void Pace(float u)
    {
        if (slowGpu + slowCpu > 0) System.Threading.Thread.Sleep((int)(slowGpu * fit * fit + slowCpu));
        if (!rp || Autopilot.On || Game.I.Warming) return; if (!Smooth) { if (step > 0) Fit(0); return; }
        if (u > .2f || pix < .9f || !Application.isFocused && slowGpu + slowCpu == 0) { sum = 0; seen = 0; return; }   // loading, or a different window
        sum += u; seen++; if (sum < 2) return; float ms = sum / seen * 1000; sum = 0; seen = 0;
        if (trying) { trying = false; if (ms > before * .93f) { useless = true; gaveUp = Time.unscaledTime; Fit(from); return; } }
        if (useless && Time.unscaledTime - gaveUp > 90) useless = false;   // perhaps something else was busy: ask again
        if (ms > 23)
        {
            calm = 0; if (useless || step >= Steps.Length - 1) return;
            if (Time.unscaledTime - rose < 15) { floor = step + 1; Fit(floor); return; }   // that was one step too many
            before = ms; trying = true; from = step; Fit(Mathf.Min(step + (step == 0 ? 2 : 1), Steps.Length - 1));   // the first try is a big one: a small one is hard to tell from luck
        }
        else if (ms < 17.6f && step > floor) { calm += 2; if (calm >= 24) { rose = Time.unscaledTime; Fit(step - 1); } }
        else calm = 0;
    }
    void Update()
    {
        if (rp != GraphicsSettings.currentRenderPipeline) Pipe(); Pace(Time.unscaledDeltaTime);
        float u = Hud.Dt, d = Time.deltaTime; if (dof && blur != blurTo) { blur = Mathf.MoveTowards(blur, blurTo, u * 4); dof.mode.Override(blur > 0 ? DepthOfFieldMode.Bokeh : DepthOfFieldMode.Off); dof.focusDistance.Override(Mathf.Lerp(8, .1f, Ui.Out(blur))); }
        exposure = Mathf.MoveTowards(exposure, target, d * rate); tint = Color.Lerp(tint, tintTo, d * 2); saturation = Mathf.Lerp(saturation, satTo, d * 2);
        col.postExposure.Override(exposure + zone + Bright); col.colorFilter.Override(tint); col.saturation.Override(saturation); ca.intensity.Override(Calm ? 0 : aberration);
    }
}
