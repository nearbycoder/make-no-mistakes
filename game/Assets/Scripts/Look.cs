using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
/// Everything between the camera and your eyes: exposure, tint, and how many pixels Nigel can afford.
public class Look : MonoBehaviour
{
    public Volume volume; ColorAdjustments col; Bloom bloom; ChromaticAberration ca; Vignette vig; FilmGrain grain;
    public float exposure, target, zone, rate = 1.5f, aberration; public Color tint = Color.white, tintTo = Color.white; public float saturation, satTo;
    float baseScale = 1; UniversalRenderPipelineAsset rp;
    void Awake()
    {
        var p = volume.profile; p.TryGet(out col); p.TryGet(out bloom); p.TryGet(out ca); p.TryGet(out vig); p.TryGet(out grain);
        rp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset; if (rp) { if (saved == 0) saved = rp.renderScale; baseScale = saved; Pixels(1); }
    }
    static float saved;
    public void Pixels(float f) { if (!rp) return; rp.renderScale = Mathf.Max(.1f, baseScale * f); rp.upscalingFilter = f < .9f ? UpscalingFilterSelection.Point : UpscalingFilterSelection.Auto; }
    void OnDestroy() { Pixels(1); }
    public void Snap() { exposure = target; tint = tintTo; saturation = satTo; }
    void Update()
    {
        float d = Time.deltaTime; exposure = Mathf.MoveTowards(exposure, target, d * rate); tint = Color.Lerp(tint, tintTo, d * 2); saturation = Mathf.Lerp(saturation, satTo, d * 2);
        col.postExposure.Override(exposure + zone); col.colorFilter.Override(tint); col.saturation.Override(saturation); ca.intensity.Override(aberration);
    }
}
