using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TextCore.LowLevel;

/// Project settings, render pipeline, fonts and every material. Run once, or again after changing a table here.
public static class Setup
{
    const string M = "Assets/Materials/";
    [MenuItem("Sam/1 Setup")]
    public static void Run() { Directory.CreateDirectory(M + "Scans"); Directory.CreateDirectory("Assets/Settings"); Project(); Pipeline(); Fonts(); Materials(); AssetDatabase.SaveAssets(); Debug.Log("SAM setup ok"); }
    public static void Check() => Debug.Log("SAM compiles");

    static void Project()
    {
        PlayerSettings.companyName = "Nearby Coder"; PlayerSettings.productName = "Make No Mistakes"; PlayerSettings.bundleVersion = "2.0.0"; PlayerSettings.colorSpace = ColorSpace.Linear;
        foreach (var t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.Android, NamedBuildTarget.iOS }) PlayerSettings.SetApplicationIdentifier(t, "com.nearbycoder.makenomistakes");
        PlayerSettings.runInBackground = true; PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation; PlayerSettings.allowedAutorotateToPortrait = PlayerSettings.allowedAutorotateToPortraitUpsideDown = false; PlayerSettings.allowedAutorotateToLandscapeLeft = PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.defaultScreenWidth = 1600; PlayerSettings.defaultScreenHeight = 900; PlayerSettings.resizableWindow = true; PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow; PlayerSettings.statusBarHidden = true; PlayerSettings.gcIncremental = true; PlayerSettings.bakeCollisionMeshes = true;
        var ps = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]); var ih = ps.FindProperty("activeInputHandler"); if (ih != null) ih.intValue = 1; ps.ApplyModifiedPropertiesWithoutUndo();
        PlayerSettings.SplashScreen.show = false;
        PlayerSettings.SplashScreen.showUnityLogo = false; PlayerSettings.SplashScreen.backgroundColor = Color.black; Icons();
    }
    static void Icons()
    {
        Texture2D T(string n) => AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Icon/{n}.png"); var icon = T("icon"); PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        foreach (var t in new[] { NamedBuildTarget.Standalone, NamedBuildTarget.iOS, NamedBuildTarget.Android }) foreach (var kind in PlayerSettings.GetSupportedIconKinds(t)) { var ps = PlayerSettings.GetPlatformIcons(t, kind); foreach (var p in ps) if (p.maxLayerCount > 1) p.SetTextures(new[] { icon, T("clear"), T("mono") }.Take(p.maxLayerCount).ToArray()); else p.SetTexture(icon); PlayerSettings.SetPlatformIcons(t, kind, ps); }
    }

    static T Make<T>(string p) where T : ScriptableObject { var a = AssetDatabase.LoadAssetAtPath<T>(p); if (!a) { a = ScriptableObject.CreateInstance<T>(); AssetDatabase.CreateAsset(a, p); } return a; }
    static void Pipeline()
    {
        UniversalRenderPipelineAsset Rp(string n, bool hi)
        {
            var path = $"Assets/Settings/{n}_Renderer.asset"; var rd = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
            if (!rd) { rd = ScriptableObject.CreateInstance<UniversalRendererData>(); AssetDatabase.CreateAsset(rd, path); rd.postProcessData = AssetDatabase.LoadAssetAtPath<PostProcessData>("Packages/com.unity.render-pipelines.universal/Runtime/Data/PostProcessData.asset"); }
            rd.renderingMode = hi ? RenderingMode.ForwardPlus : RenderingMode.Forward;
            if (hi && !rd.rendererFeatures.Any(f => f))
            {
                var f = (ScriptableRendererFeature)ScriptableObject.CreateInstance(typeof(UniversalRendererData).Assembly.GetType("UnityEngine.Rendering.Universal.ScreenSpaceAmbientOcclusion")); f.name = "SSAO"; AssetDatabase.AddObjectToAsset(f, rd); rd.rendererFeatures.Add(f);
                var s = new SerializedObject(f); void S(string k, float v) { var p = s.FindProperty("m_Settings." + k); if (p == null) { Debug.LogWarning("ssao " + k); return; } if (p.propertyType == SerializedPropertyType.Float) p.floatValue = v; else if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v > 0; else p.intValue = (int)v; }
                S("Intensity", 1.1f); S("Radius", .28f); S("DirectLightingStrength", .3f); S("Downsample", 0); s.ApplyModifiedPropertiesWithoutUndo();
                var rs = new SerializedObject(rd); var map = rs.FindProperty("m_RendererFeatureMap"); AssetDatabase.TryGetGUIDAndLocalFileIdentifier(f, out string _, out long id); map.arraySize = 1; map.GetArrayElementAtIndex(0).longValue = id; rs.ApplyModifiedPropertiesWithoutUndo();
            }
            rd.SetDirty(); EditorUtility.SetDirty(rd);
            var ap = $"Assets/Settings/{n}.asset"; var a = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(ap); if (!a) { a = UniversalRenderPipelineAsset.Create(rd); AssetDatabase.CreateAsset(a, ap); }
            a.msaaSampleCount = hi ? 4 : 2; a.supportsHDR = true; a.shadowDistance = 45; a.shadowCascadeCount = hi ? 3 : 1; a.maxAdditionalLightsCount = 8; a.renderScale = hi ? 1 : .85f; a.supportsCameraDepthTexture = hi; a.useSRPBatcher = true;
            var so = new SerializedObject(a); void P(string k, int v) { var p = so.FindProperty(k); if (p == null) { Debug.LogWarning("urp " + k); return; } if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v > 0; else p.intValue = v; }
            P("m_MainLightShadowsSupported", 1); P("m_MainLightShadowmapResolution", hi ? 4096 : 1024); P("m_AdditionalLightShadowsSupported", hi ? 1 : 0); P("m_AdditionalLightsShadowmapResolution", hi ? 4096 : 2048); P("m_SoftShadowsSupported", 1); P("m_ReflectionProbeBlending", 1); P("m_ReflectionProbeBoxProjection", 1); foreach (var k in new[] { "m_SupportsLightCookies", "m_EnableLODCrossFade", "m_SupportsLightLayers", "m_MixedLightingSupported", "m_SupportScreenSpaceLensFlare", "m_SupportDataDrivenLensFlare", "m_UseAdaptivePerformance", "m_SupportsTerrainHoles" }) P(k, 0); so.ApplyModifiedPropertiesWithoutUndo(); EditorUtility.SetDirty(a); return a;
        }
        var high = Rp("High", true); var low = Rp("Low", false); GraphicsSettings.defaultRenderPipeline = high;
        // keep only the shader versions this game can ask for
        var gs = new SerializedObject(GraphicsSettings.GetGraphicsSettings()); void K(string k, int v) { var p = gs.FindProperty(k); if (p == null) { Debug.LogWarning("urp graphics " + k); return; } if (p.propertyType == SerializedPropertyType.Boolean) p.boolValue = v > 0; else p.intValue = v; }
        K("m_LightmapStripping", 1); K("m_LightmapKeepPlain", 0); K("m_LightmapKeepDirCombined", 1); K("m_LightmapKeepDynamicPlain", 0); K("m_LightmapKeepDynamicDirCombined", 0); K("m_LightmapKeepShadowMask", 0); K("m_LightmapKeepSubtractive", 0); K("m_FogStripping", 1); K("m_FogKeepLinear", 0); K("m_FogKeepExp", 0); K("m_FogKeepExp2", 1); gs.ApplyModifiedPropertiesWithoutUndo();
        // two quality levels: desktop gets High, web and phones get Low
        var qs = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/QualitySettings.asset")[0]); var arr = qs.FindProperty("m_QualitySettings"); while (arr.arraySize > 2) arr.DeleteArrayElementAtIndex(0); if (arr.arraySize < 2) arr.arraySize = 2;
        for (int i = 0; i < 2; i++) { var q = arr.GetArrayElementAtIndex(i); q.FindPropertyRelative("name").stringValue = i == 0 ? "Low" : "High"; q.FindPropertyRelative("customRenderPipeline").objectReferenceValue = i == 0 ? low : high; q.FindPropertyRelative("vSyncCount").intValue = 1; q.FindPropertyRelative("anisotropicTextures").intValue = 2; q.FindPropertyRelative("lodBias").floatValue = 2; var ex = q.FindPropertyRelative("excludedTargetPlatforms"); if (ex != null) ex.arraySize = 0; }
        var def = qs.FindProperty("m_PerPlatformDefaultQuality"); def.ClearArray(); int k = 0; foreach (var (p, v) in new[] { ("Standalone", 1), ("Android", 0), ("iPhone", 0), ("WebGL", 0), ("Server", 0) }) { def.InsertArrayElementAtIndex(k); var e = def.GetArrayElementAtIndex(k++); e.FindPropertyRelative("first").stringValue = p; e.FindPropertyRelative("second").intValue = v; }
        qs.FindProperty("m_CurrentQuality").intValue = 1; qs.ApplyModifiedPropertiesWithoutUndo();
    }

    static readonly string Chars = new(Enumerable.Range(32, 95).Select(i => (char)i).Concat("£€©–—‘’“”•…×−→←↑↓✓▲▼█▓░·°").ToArray());
    static void Fonts()
    {
        foreach (var (n, px) in new[] { ("YoungSerif-Regular", 90), ("Archivo-Medium", 72), ("Archivo-ExtraBold", 72), ("IBMPlexMono-Regular", 64), ("IBMPlexMono-Medium", 64), ("Caveat-Bold", 80) })
        {
            var p = $"Assets/Resources/Fonts/{n}.asset"; Directory.CreateDirectory("Assets/Resources/Fonts"); if (File.Exists(p)) continue;
            var f = AssetDatabase.LoadAssetAtPath<Font>($"Assets/Fonts/{n}.ttf"); if (!f) { Debug.LogError("font " + n); continue; }
            var a = TMP_FontAsset.CreateFontAsset(f, px, 9, GlyphRenderMode.SDFAA, 1024, 1024, AtlasPopulationMode.Dynamic); a.name = n; AssetDatabase.CreateAsset(a, p);
            a.atlasTexture.name = n + " atlas"; a.material.name = n + " mat"; AssetDatabase.AddObjectToAsset(a.atlasTexture, a); AssetDatabase.AddObjectToAsset(a.material, a);
            a.TryAddCharacters(Chars, out var miss); a.atlasPopulationMode = AtlasPopulationMode.Static; EditorUtility.SetDirty(a); Debug.Log($"SAM font {n} glyphs={a.characterTable.Count} missing=[{miss}]");
        }
        AssetDatabase.SaveAssets();
    }

    // name, texture, tint, metres per repeat, smoothness, metallic, normal strength
    static readonly (string n, string tex, string tint, float m, float s, float metal, float nor)[] T = {
        // props
        ("wood", "ash_veneer", "b5946c", .9f, .75f, 0, .6f), ("wood_dark", "black_walnut_veneer_01", "5a3f2e", 1.1f, .95f, 0, .6f), ("metal", "", "a9adb0", 1, .62f, 1, 0), ("metal_dark", "", "46494d", 1, .5f, .45f, 0),
        ("white", "", "d9d8d4", 1, .42f, 0, 0), ("black", "", "17181a", 1, .5f, 0, 0), ("beige", "", "b8b3a6", 1, .4f, 0, 0), ("fabric", "jogging_melange", "58646b", .3f, .5f, 0, 1), ("leather", "brown_leather", "3f3029", .7f, .9f, 0, 1),
        ("paper", "", "e6e3da", 1, .12f, 0, 0), ("ceramic", "", "d6d3cc", 1, .82f, 0, 0), ("clip", "", "c2c6c9", 1, .74f, .8f, 0), ("soil", "brown_mud_02", "4a3a2c", 1, .4f, 0, 1), ("trim", "", "d5d3cd", 1, .4f, 0, 0), ("brass", "", "b08d4c", 1, .72f, 1, 0), ("gold", "", "d0a24a", 1, .84f, 1, 0),
        ("red", "", "a11d18", 1, .7f, 0, 0), ("green", "", "2c6a47", 1, .5f, 0, 0), ("yellow", "", "c99a1c", 1, .5f, 0, 0), ("leaf", "", "3f5a2c", 1, .3f, 0, 0), ("rubber", "", "242526", 1, .2f, 0, 0), ("stone", "concrete_wall_004", "96948f", 1, .5f, 0, 1.2f),
        ("skin", "", "c08a6c", 1, .4f, 0, 0), ("hair", "", "2a1d14", 1, .4f, 0, 0), ("brow", "", "2a1d14", 1, .4f, 0, 0), ("short", "", "2a1d14", 1, .4f, 0, 0), ("hoodie", "", "4a5058", 1, .15f, 0, 0), ("suit", "", "3c4654", 1, .15f, 0, 0), ("denim", "denim_fabric", "4a5a70", .5f, .3f, 0, 1), ("shoe", "", "222222", 1, .4f, 0, 0),
        ("hay", "thatch_roof_angled", "b89a5e", .8f, .3f, 0, 1.2f), ("cake", "sparse_grass", "c08a45", .2f, .25f, 0, .5f), ("icing", "", "f3efe2", 1, .7f, 0, 0), ("lemon", "", "e2bd2a", 1, .55f, 0, 0), ("cloth", "rough_linen", "5e5a51", .8f, .25f, 0, 1), ("grass", "leafy_grass", "5d6a38", 2.2f, .25f, 0, 1),
        // rooms
        ("w_office", "painted_plaster_wall", "cfcbc2", 2.6f, .5f, 0, .5f), ("w_warm", "beige_wall_001", "c9bda9", 2.4f, .5f, 0, .6f), ("w_green", "painted_plaster_wall", "5c7566", 2.6f, .6f, 0, .6f), ("w_blue", "painted_plaster_wall", "75868f", 2.6f, .6f, 0, .6f), ("w_ochre", "painted_plaster_wall", "b4925a", 2.6f, .6f, 0, .6f), ("w_red", "painted_plaster_wall", "83403a", 2.6f, .6f, 0, .7f),
        ("w_walnut", "black_walnut_veneer_01", "7a5a45", 1.3f, .9f, 0, .5f), ("w_concrete", "concrete_wall_004", "a09e99", 3, .6f, 0, 1), ("w_panels", "concrete_panels", "8f8e8b", 4, .6f, 0, 1), ("w_factory", "factory_wall", "a8a8a3", 3, .6f, 0, 1), ("w_gallery", "beige_wall_001", "dad6cd", 3, .4f, 0, .3f), ("w_velvet", "velour_velvet", "5a2a2c", 1, .5f, 0, 1),
        ("w_pirate", "black_walnut_veneer_01", "6a4a30", .8f, .5f, 0, 1.5f),
        ("f_carpet", "carpet_tile", "565d61", 2, 1, 0, 1), ("f_carpet_warm", "carpet_tile", "7d6c5a", 2, 1, 0, 1), ("f_carpet_red", "carpet_tile", "743a33", 2, 1, 0, 1), ("f_parquet", "herringbone_parquet", "8f6a49", 1.6f, .95f, 0, .7f), ("f_marble", "marble_01", "bdb7aa", 2.2f, 1, 0, .3f), ("f_granite", "granite_tile", "94928d", 2, .95f, 0, .6f),
        ("f_concrete", "concrete_floor_02", "8f8d88", 3, .85f, 0, 1), ("f_antislip", "anti_slip_concrete", "83837f", 1.6f, .7f, 0, 1), ("f_grass", "leafy_grass", "606c3b", 2.4f, .2f, 0, 1), ("f_mud", "sparse_grass", "7a7550", 2.4f, .25f, 0, 1), ("f_tile", "granite_tile", "c0beb8", 1.2f, 1, 0, .4f),
        ("c_tile", "ceil_grid", "e2e0da", 1.2f, .5f, 0, 1), ("c_white", "painted_plaster_wall", "dedcd6", 3, .3f, 0, .3f), ("c_dark", "concrete_panels", "505154", 4, .4f, 0, 1), ("skirt", "", "c9c7c1", 1, .45f, 0, 0),
        ("f_sand", "playground_sand", "c8a873", 1.6f, .15f, 0, 1), ("w_brick", "red_brick", "75503f", 2.2f, .4f, 0, 1.2f), ("w_brick_grey", "factory_brick", "8d8578", 2.4f, .45f, 0, 1.2f), ("w_stone", "castle_brick_07", "7f7466", 2.6f, .5f, 0, 1.3f), ("w_tiles", "long_white_tiles", "cfd2cc", 1.6f, 1, 0, .8f), ("f_stage", "wood_floor", "5b3f2b", 2.2f, .8f, 0, .8f), ("f_oak", "wood_floor", "a3805a", 2.4f, .8f, 0, .7f), ("f_grate", "metal_grate_rusty", "5f5a54", 1.2f, .8f, .5f, 1.2f), ("w_black", "painted_plaster_wall", "26272a", 3, .4f, 0, .4f), ("w_duct", "", "8f9498", 1, .55f, .7f, 0),
        ("solar", "", "16264a", 1, .9f, .4f, 0), ("cardboard", "", "a98757", 1, .15f, 0, 0), ("breast", "", "c4562a", 1, .2f, 0, 0), ("soup", "", "a4482a", 1, .75f, 0, 0),
        // the good office
        ("felt", "velour_velvet", "7f8a7b", .5f, .2f, 0, 1), ("felt_black", "", "121314", 1, .1f, 0, 0), ("felt_navy", "velour_velvet", "35404e", .5f, .2f, 0, 1), ("felt_sage", "velour_velvet", "74866f", .5f, .2f, 0, 1), ("felt_ochre", "velour_velvet", "ab7f38", .5f, .2f, 0, 1), ("felt_rust", "velour_velvet", "94503a", .5f, .2f, 0, 1), ("felt_grey", "velour_velvet", "63686b", .5f, .2f, 0, 1),
        ("boucle", "polar_fleece", "c3baa9", .5f, .3f, 0, 1.4f), ("linen", "rough_linen", "d3cdbf", .5f, .3f, 0, 1), ("rug", "polar_fleece", "6d7a69", .5f, .3f, 0, 1.6f), ("enamel_sage", "", "74866f", 1, .6f, 0, 0), ("enamel_ochre", "", "b9852f", 1, .6f, 0, 0), ("enamel_white", "", "dad8d2", 1, .6f, 0, 0), ("enamel_blue", "", "2c5680", 1, .6f, 0, 0), ("enamel_red", "", "9a2c22", 1, .6f, 0, 0), ("gilt", "", "c99b45", 1, .72f, .25f, 0), ("w_rock", "rock_pitted_mossy", "7a7061", 9, .2f, 0, 1.4f), ("c_deck", "painted_plaster_wall", "bcbbb6", 3, .3f, 0, .5f), ("w_sage", "painted_plaster_wall", "7b8b78", 2.6f, .5f, 0, .5f),
        ("marble", "marble_01", "cdc9c0", 1.4f, 1, 0, .3f), ("void", "", "050507", 1, .72f, 0, 0),
    };
    // the tint column says what colour the surface should look on average, whatever the scan's own colour is
    static Dictionary<string, Color> means; static Color Toward(string tex, Color want) { means ??= File.ReadAllLines("Assets/Editor/TextureMeans.txt").Select(l => l.Split(' ')).ToDictionary(a => a[0], a => new Color(Num(a[1]), Num(a[2]), Num(a[3]))); var m = means[tex]; var w = want.linear; float K(float a, float b) => Mathf.Clamp(a / Mathf.Max(b, .01f), .02f, 6); float l = K(w.r * .2126f + w.g * .7152f + w.b * .0722f, m.r * .2126f + m.g * .7152f + m.b * .0722f); return Color.Lerp(new Color(K(w.r, m.r), K(w.g, m.g), K(w.b, m.b)), new Color(l, l, l), tex.Contains("veneer") || tex.Contains("parquet") ? .65f : 0).gamma; }
    static Color Hex(string h) { ColorUtility.TryParseHtmlString("#" + h, out var c); return c; }
    static Texture2D Tex(string p) { var t = AssetDatabase.LoadAssetAtPath<Texture2D>(p); if (!t) Debug.LogError("no texture " + p); return t; }
    static Material Mat(string path, string shader = "Universal Render Pipeline/Lit") { var s = Shader.Find(shader); if (!s) Debug.LogError("no shader " + shader); var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (!m) { m = new Material(s); AssetDatabase.CreateAsset(m, path); } else m.shader = s; m.enableInstancing = true; EditorUtility.SetDirty(m); return m; }
    static void Maps(Material m, Texture d, Texture n, Texture ms, float nor)
    {
        m.SetTexture("_BaseMap", d); if (n) { m.SetTexture("_BumpMap", n); m.SetFloat("_BumpScale", nor); m.EnableKeyword("_NORMALMAP"); } else m.DisableKeyword("_NORMALMAP");
        if (ms) { m.SetTexture("_MetallicGlossMap", ms); m.EnableKeyword("_METALLICSPECGLOSSMAP"); } else m.DisableKeyword("_METALLICSPECGLOSSMAP");
    }
    public static void Clear(Material m, float alpha)
    {
        m.SetFloat("_Surface", 1); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = (int)RenderQueue.Transparent; m.SetFloat("_SrcBlend", (float)BlendMode.One); m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0); m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.EnableKeyword("_ALPHAPREMULTIPLY_ON"); m.SetFloat("_BlendModePreserveSpecular", 1); var c = m.GetColor("_BaseColor"); c.a = alpha; m.SetColor("_BaseColor", c); m.SetShaderPassEnabled("ShadowCaster", false); m.SetShaderPassEnabled("DepthOnly", false);
    }
    public static void Glow(Material m, Color c, Texture t = null) { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission | MaterialGlobalIlluminationFlags.BakedEmission; m.SetColor("_EmissionColor", c); if (t) m.SetTexture("_EmissionMap", t); }
    public static Material ArtMat(string tex, bool screen)
    {
        var p = $"{M}Art/{(screen ? "screen_" : "art_")}{tex}.mat"; Directory.CreateDirectory(M + "Art"); var had = AssetDatabase.LoadAssetAtPath<Material>(p); if (had && !force) return had; var m = Mat(p); var t = Tex($"Assets/Art/{tex}.png"); m.name = (screen ? "screen_" : "art_") + tex;
        if (screen) { m.SetTexture("_BaseMap", t); m.SetColor("_BaseColor", new Color(.03f, .03f, .03f)); Glow(m, Color.white * 1.25f, t); m.SetFloat("_Smoothness", .8f); } else { m.SetTexture("_BaseMap", t); m.SetFloat("_Smoothness", .28f); m.SetColor("_BaseColor", new Color(.92f, .92f, .92f)); }
        return m;
    }
    static bool force = true;
    static void Materials()
    {
        foreach (var x in T)
        {
            var m = Mat($"{M}{x.n}.mat"); m.SetColor("_BaseColor", x.tex == "" ? Hex(x.tint) : Toward(x.tex, Hex(x.tint))); m.SetFloat("_Smoothness", x.s); m.SetFloat("_Metallic", x.metal);
            if (x.tex != "") { var b = "Assets/Textures/" + x.tex; Maps(m, Tex(b + "_diff.jpg"), Tex(b + "_nor.jpg"), Tex(b + "_ms.png"), x.nor); var s = Vector2.one / x.m; m.SetTextureScale("_BaseMap", s); }
        }
        var g = Mat(M + "glass.mat"); g.SetColor("_BaseColor", Hex("9db4b8")); g.SetFloat("_Smoothness", .95f); Clear(g, .18f);
        foreach (var (n, c, k) in new[] { ("lamp", "ffd9a8", 6f), ("light", "fff1dc", 5f), ("light_cool", "e6f0ff", 5f), ("light_dim", "ffd9a8", 1.6f), ("led", "4fc3ff", 4f), ("led2", "ffa032", 4f), ("led_red", "ff2a18", 5f), ("led_green", "35ff7a", 4f), ("screen", "9fd8ff", .5f), ("window_sky", "dfe9f5", 4.5f) }) { var m = Mat($"{M}{n}.mat"); m.SetColor("_BaseColor", n == "screen" ? Color.black : Color.white * .8f); m.SetFloat("_Smoothness", .6f); Glow(m, Hex(c).linear * k); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission; }
        var fr = Mat(M + "frost.mat"); fr.SetColor("_BaseColor", Hex("dbe3e3")); fr.SetFloat("_Smoothness", .3f); Clear(fr, .55f); var wa = Mat(M + "water.mat"); wa.SetColor("_BaseColor", Hex("5f8f98")); wa.SetFloat("_Smoothness", .97f); Clear(wa, .55f);
        foreach (var (n, c, k) in new[] { ("neon", "ff5a36", 7f), ("neon_blue", "4f9dff", 7f) }) { var m = Mat($"{M}{n}.mat"); m.SetColor("_BaseColor", Color.white * .8f); Glow(m, Hex(c).linear * k); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeDirectEmission; }
        var sp = Mat(M + "sky_space.mat", "Skybox/Panoramic"); sp.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture>("Assets/Textures/space.jpg")); sp.SetFloat("_Exposure", 1); sp.SetColor("_Tint", new Color(.5f, .5f, .5f)); sp.SetFloat("_Rotation", 0);
        var ct = Mat(M + "sky_city.mat", "Skybox/Panoramic"); ct.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture>("Assets/Textures/city.jpg")); ct.SetFloat("_Exposure", 3.4f); ct.SetColor("_Tint", new Color(.5f, .5f, .5f)); ct.SetFloat("_Rotation", 0);
        var ct2 = Mat(M + "sky_city2.mat", "Skybox/Panoramic"); ct2.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture>("Assets/Textures/city.jpg")); ct2.SetFloat("_Exposure", 2.1f); ct2.SetColor("_Tint", new Color(.5f, .5f, .5f)); ct2.SetFloat("_Rotation", 0);
        Mat(M + "art.mat").SetColor("_BaseColor", Color.gray);
        // screens and posters are one material per picture
        foreach (var f in Directory.GetFiles("Assets/Art", "*.png")) { var n = Path.GetFileNameWithoutExtension(f); ArtMat(n, n.StartsWith("scr_") || n is "s_exit"); }
        // scanned objects
        foreach (var dir in Directory.GetDirectories("Assets/Scans")) foreach (var js in Directory.GetFiles(dir, "*.json"))
            foreach (var (key, v) in Json(File.ReadAllText(js)))
            {
                var m = Mat($"{M}Scans/{key}.mat"); string F(string k) => v.TryGetValue(k, out var s) && s != "" && s != "null" ? dir + "/" + s : null;
                Maps(m, F("diff") != null ? Tex(F("diff")) : null, F("nor") != null ? Tex(F("nor")) : null, F("ms") != null ? Tex(F("ms")) : null, 1);
                m.SetColor("_BaseColor", v.TryGetValue("color", out var c) && c.StartsWith("[") ? Arr(c) : Color.white); m.SetFloat("_Smoothness", F("ms") != null ? .9f : v.TryGetValue("rough", out var r) ? 1 - Num(r) : .3f); m.SetFloat("_Metallic", v.TryGetValue("metal", out var mt) ? Num(mt) : 0);
                if (v.TryGetValue("cut", out var cut) && cut == "true") { m.SetFloat("_AlphaClip", 1); m.SetFloat("_Cutoff", .4f); m.EnableKeyword("_ALPHATEST_ON"); m.SetFloat("_Cull", 0); m.renderQueue = (int)RenderQueue.AlphaTest; m.SetOverrideTag("RenderType", "TransparentCutout"); m.doubleSidedGI = true; }
                if (v.TryGetValue("glass", out var gl) && gl == "true") Clear(m, .2f);
            }
        foreach (var (n, hdr, e) in new[] { ("sky_day", "farm_field_puresky", 1f), ("sky_night", "clarens_night_02", .16f) }) { var m = Mat($"{M}{n}.mat", "Skybox/Panoramic"); m.SetTexture("_MainTex", AssetDatabase.LoadAssetAtPath<Texture>($"Assets/Textures/{hdr}.hdr")); m.SetFloat("_Exposure", e); m.SetColor("_Tint", n == "sky_night" ? new Color(.34f, .42f, .62f) : new Color(.5f, .5f, .5f)); m.SetFloat("_Rotation", n == "sky_night" ? 0 : 150); }
        foreach (var n in new[] { 1, 2 }) { var gm = AssetDatabase.LoadAssetAtPath<Material>($"{M}Scans/scan_grass_medium_0{n}_0.mat"); if (gm) { gm.SetColor("_BaseColor", new Color(1.25f, 1.2f, .95f)); gm.SetFloat("_Smoothness", .25f); } }
        var cl = Mat(M + "cloth.mat"); cl.SetFloat("_ReceiveShadows", 0); cl.EnableKeyword("_RECEIVE_SHADOWS_OFF");
        var cp = Mat(M + "clip_pile.mat"); cp.SetColor("_BaseColor", Hex("8c9094")); cp.SetFloat("_Metallic", .9f); cp.SetFloat("_Smoothness", .55f); cp.SetTexture("_BumpMap", Tex("Assets/Textures/thatch_roof_angled_nor.jpg")); cp.EnableKeyword("_NORMALMAP"); cp.SetFloat("_BumpScale", 2); cp.SetTextureScale("_BaseMap", Vector2.one * .7f);
        Mat(M + "flame.mat", "Sam/Flame"); foreach (var n in new[] { "spark", "confetti" }) { var pm = Mat($"{M}{n}.mat", "Universal Render Pipeline/Particles/Unlit"); pm.SetColor("_BaseColor", n == "spark" ? new Color(6, 4, 2) : new Color(.7f, .7f, .7f)); pm.SetFloat("_Cull", 0); }
        var add = Mat(M + "tokens.mat", "Sam/Tokens"); add.SetTexture("_MainTex", Tex("Assets/Art/fx_tokens.png"));
    }
    static float Num(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
    static Color Arr(string s) { var v = s.Trim('[', ']').Split(',').Select(x => Num(x.Trim())).ToArray(); return new Color(v[0], v[1], v[2]).gamma; }
    static IEnumerable<(string, Dictionary<string, string>)> Json(string s)
    {
        foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(s, "\"([^\"]+)\"\\s*:\\s*\\{([^}]*)\\}")) { var d = new Dictionary<string, string>(); foreach (System.Text.RegularExpressions.Match k in System.Text.RegularExpressions.Regex.Matches(m.Groups[2].Value, "\"(\\w+)\"\\s*:\\s*(\"[^\"]*\"|\\[[^\\]]*\\]|[^,\\s]+)")) d[k.Groups[1].Value] = k.Groups[2].Value.Trim('"'); yield return (m.Groups[1].Value, d); }
    }

    [MenuItem("Sam/Report")]
    public static void Report()
    {
        var sb = new System.Text.StringBuilder();
        foreach (var p in AssetDatabase.FindAssets("t:Model", new[] { "Assets/Models", "Assets/Scans" }).Select(AssetDatabase.GUIDToAssetPath).OrderBy(x => x))
        {
            var g = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(p)); var rs = g.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) { sb.AppendLine(p + " EMPTY"); continue; } var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            sb.AppendLine($"{Path.GetFileNameWithoutExtension(p)} min{b.min.ToString("F2")} max{b.max.ToString("F2")} tris={rs.Sum(r => (r is SkinnedMeshRenderer k ? k.sharedMesh : r.GetComponent<MeshFilter>().sharedMesh).triangles.Length / 3)} parts={rs.Length} mats={string.Join(",", rs.SelectMany(r => r.sharedMaterials).Select(m => m ? m.name : "null").Distinct())}"); Object.DestroyImmediate(g);
        }
        File.WriteAllText("../.work/models.txt", sb.ToString());
    }
}

/// How each kind of file is imported.
class Importers : AssetPostprocessor
{
    public override uint GetVersion() => 8;   // raise this after changing anything below
    void OnPreprocessModel()
    {
        var m = (ModelImporter)assetImporter; m.importAnimation = false; m.animationType = ModelImporterAnimationType.None; m.importCameras = m.importLights = false; m.importBlendShapes = false; m.isReadable = assetPath.Contains("paperclip") || assetPath.Contains("grass_medium") || assetPath.Contains("sam_far") || assetPath.Contains("sam_dot") || assetPath.EndsWith("/field.fbx") || assetPath.EndsWith("/lift.fbx") || assetPath.EndsWith("/robot.fbx"); m.meshCompression = ModelImporterMeshCompression.Medium;
        m.generateSecondaryUV = assetPath.StartsWith("Assets/Models") && !assetPath.Contains("sam_far") && !assetPath.Contains("paperclip"); m.materialImportMode = ModelImporterMaterialImportMode.ImportStandard; m.importTangents = ModelImporterTangents.CalculateMikk;
    }
    void OnPreprocessTexture()
    {
        var t = (TextureImporter)assetImporter; var p = assetPath; if (p.Contains("TextMesh")) return; if (p.StartsWith("Assets/Icon")) { t.mipmapEnabled = false; t.npotScale = TextureImporterNPOTScale.None; t.textureCompression = TextureImporterCompression.Uncompressed; t.alphaIsTransparency = true; return; } t.mipmapEnabled = true; t.anisoLevel = 6; t.streamingMipmaps = false;
        if (p.EndsWith(".hdr") || p.EndsWith("/space.jpg") || p.EndsWith("/city.jpg")) { t.maxTextureSize = 4096; t.npotScale = TextureImporterNPOTScale.None; t.wrapModeU = TextureWrapMode.Repeat; t.wrapModeV = TextureWrapMode.Clamp; t.mipmapEnabled = false; foreach (var w in new[] { "WebGL", "Android", "iPhone" }) Plat(t, w, 2048); return; }
        if (p.Contains("_nor.")) t.textureType = TextureImporterType.NormalMap; if (p.Contains("_ms.")) { t.sRGBTexture = false; t.alphaSource = TextureImporterAlphaSource.FromInput; } if (p.StartsWith("Assets/Art")) { t.npotScale = TextureImporterNPOTScale.ToNearest; t.maxTextureSize = 1024; if (!p.Contains("fx_")) t.wrapMode = TextureWrapMode.Clamp; t.anisoLevel = 9; }
        if (p.Contains("_diff.png")) { t.alphaIsTransparency = true; t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .4f; }
        bool scan = p.StartsWith("Assets/Scans"), sam = p.Contains("Scans/sam"); if (!p.StartsWith("Assets/Art")) t.maxTextureSize = 2048;
        foreach (var w in new[] { "WebGL", "Android", "iPhone" }) Plat(t, w, p.StartsWith("Assets/Art") ? 1024 : w == "WebGL" && scan && !sam && p.Contains("_ms.") ? 256 : p.Contains("_ms.") || p.Contains("_nor.") && !sam ? 512 : scan && !sam ? 512 : 1024);
    }
    static void Plat(TextureImporter t, string p, int size) { var s = t.GetPlatformTextureSettings(p); s.overridden = true; s.maxTextureSize = size; s.format = TextureImporterFormat.Automatic; s.textureCompression = TextureImporterCompression.Compressed; if (p == "WebGL") { s.crunchedCompression = true; s.compressionQuality = 70; if (size <= 1024 && !t.assetPath.Contains("Scans/sam") && !t.assetPath.StartsWith("Assets/Art")) s.textureCompression = TextureImporterCompression.CompressedLQ; } t.SetPlatformTextureSettings(s); }
    void OnPreprocessAudio()
    {
        var a = (AudioImporter)assetImporter; var s = a.defaultSampleSettings; s.compressionFormat = AudioCompressionFormat.Vorbis; bool sfx = assetPath.Contains("/SFX/"), mus = assetPath.Contains("/Music/"); bool web = context.selectedBuildTarget == BuildTarget.WebGL; s.quality = sfx ? .7f : mus ? (web ? .3f : .42f) : web ? .2f : .55f; s.loadType = sfx ? AudioClipLoadType.DecompressOnLoad : AudioClipLoadType.CompressedInMemory; s.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate; s.preloadAudioData = true; a.defaultSampleSettings = s; a.loadInBackground = !sfx;
    }
}
