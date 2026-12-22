using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// Command-line builds:  script/unity.sh Build.Web -out build/web      Build.Test is a quick Mac build for the autopilot.
public static class Build
{
    static string Root => Environment.GetEnvironmentVariable("SAM_ROOT") ?? "..";
    static string Arg(string k, string d) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : d; }
    static void Go(BuildTarget t, string dflt, NamedBuildTarget n, ScriptingImplementation s, BuildOptions o = BuildOptions.None)
    {
        var path = Path.GetFullPath(Arg("-out", dflt)); Directory.CreateDirectory(Path.GetDirectoryName(path)); PlayerSettings.SetScriptingBackend(n, s); PlayerSettings.SetManagedStrippingLevel(n, s == ScriptingImplementation.IL2CPP ? ManagedStrippingLevel.Low : ManagedStrippingLevel.Disabled);
        var r = BuildPipeline.BuildPlayer(new BuildPlayerOptions { scenes = new[] { "Assets/Scenes/Game.unity" }, locationPathName = path, target = t, subtarget = t == BuildTarget.WebGL ? (int)EditorUserBuildSettings.webGLBuildSubtarget : 0, targetGroup = BuildPipeline.GetBuildTargetGroup(t), options = o });
        foreach (var e in r.steps.SelectMany(x => x.messages).Where(m => m.type is LogType.Error or LogType.Exception).Take(12)) Debug.Log("SAM build error: " + e.content);
        if (r.packedAssets.Length > 0) File.WriteAllLines($"{Root}/.work/size-{t}{(Arg("-phone", "") == "" ? "" : "-phone")}.txt", r.packedAssets.SelectMany(p => p.contents).GroupBy(c => c.sourceAssetPath).Select(g => (g.Key, n: g.Sum(c => (long)c.packedSize), k: g.First().type.Name)).OrderByDescending(g => g.n).Select(g => $"{g.n / 1e6:0.00}\t{g.k}\t{g.Key}"));
        Debug.Log($"SAM build {t} {r.summary.result} {r.summary.totalSize / 1e6:0} MB {r.summary.totalTime.TotalSeconds:0}s -> {path}"); if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(2);
    }
    public static void Test() { PlayerSettings.bakeCollisionMeshes = true; UnityEditor.OSXStandalone.UserBuildSettings.architecture = OSArchitecture.ARM64; Go(BuildTarget.StandaloneOSX, "../.work/test/Sam.app", NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x, BuildOptions.CompressWithLz4); }
    /// Same again when only the code has changed: seconds, not minutes.
    public static void Code() { UnityEditor.OSXStandalone.UserBuildSettings.architecture = OSArchitecture.ARM64; Go(BuildTarget.StandaloneOSX, "../.work/test/Sam.app", NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x, BuildOptions.BuildScriptsOnly); }
    public static void Mac() { UnityEditor.OSXStandalone.UserBuildSettings.architecture = OSArchitecture.x64ARM64; Go(BuildTarget.StandaloneOSX, "../build/mac/Make No Mistakes.app", NamedBuildTarget.Standalone, ScriptingImplementation.IL2CPP, BuildOptions.CompressWithLz4HC); }
    public static void Windows() => Go(BuildTarget.StandaloneWindows64, "../build/windows/Make No Mistakes.exe", NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x, BuildOptions.CompressWithLz4HC);
    public static void Linux() => Go(BuildTarget.StandaloneLinux64, "../build/linux/MakeNoMistakes.x86_64", NamedBuildTarget.Standalone, ScriptingImplementation.Mono2x, BuildOptions.CompressWithLz4HC);
    public static void Web()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip; PlayerSettings.WebGL.decompressionFallback = true; PlayerSettings.WebGL.dataCaching = true; PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly; PlayerSettings.WebGL.initialMemorySize = 256; PlayerSettings.WebGL.maximumMemorySize = 2048; PlayerSettings.WebGL.template = "PROJECT:Sam"; PlayerSettings.WebGL.nameFilesAsHashes = false; PlayerSettings.WebGL.powerPreference = WebGLPowerPreference.HighPerformance;
        EditorUserBuildSettings.webGLBuildSubtarget = Arg("-phone", null) == null ? WebGLTextureSubtarget.DXT : WebGLTextureSubtarget.ASTC; AssetDatabase.Refresh(); foreach (var d in new[] { "Assets/Textures", "Assets/Scans", "Assets/Art" }) AssetDatabase.ImportAsset(d, ImportAssetOptions.ImportRecursive | ImportAssetOptions.ForceUpdate);
        Go(BuildTarget.WebGL, "../build/web", NamedBuildTarget.WebGL, ScriptingImplementation.IL2CPP);
    }
    public static void Android()
    {
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64; PlayerSettings.Android.minSdkVersion = (AndroidSdkVersions)26; EditorUserBuildSettings.buildAppBundle = false; PlayerSettings.Android.useCustomKeystore = false; Go(BuildTarget.Android, "../build/android/sam.apk", NamedBuildTarget.Android, ScriptingImplementation.IL2CPP, BuildOptions.CompressWithLz4HC);
    }
    public static void IOS() { PlayerSettings.iOS.targetOSVersionString = "15.0"; PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK; PlayerSettings.iOS.appleEnableAutomaticSigning = false; Go(BuildTarget.iOS, "../build/ios", NamedBuildTarget.iOS, ScriptingImplementation.IL2CPP); }
}
