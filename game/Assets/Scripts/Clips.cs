using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
/// Voices and music. In a browser they arrive one at a time, just before they are needed, so that the game can start sooner.
public static class Clips
{
#if UNITY_WEBGL && !UNITY_EDITOR
    class Job { public UnityWebRequest req; public AudioClip clip; public bool done; public int tries; }
    static readonly Dictionary<string, Job> jobs = new(); static readonly Queue<string> old = new();
    static void Send(string path, Job j) { j.tries++; j.req = UnityWebRequestMultimedia.GetAudioClip($"{Application.streamingAssetsPath}/{path}.mp3", AudioType.MPEG); var op = j.req.SendWebRequest(); op.completed += _ => { if (j.req.result == UnityWebRequest.Result.Success) { j.clip = DownloadHandlerAudioClip.GetContent(j.req); j.clip.name = path; j.done = true; } else if (j.tries < 3) { j.req.Dispose(); Send(path, j); return; } else { Debug.LogWarning("no sound " + path); j.done = true; } j.req.Dispose(); }; }
    public static void Want(string path) { if (jobs.ContainsKey(path)) return; var j = new Job(); jobs[path] = j; Send(path, j); if (path.StartsWith("VO")) { old.Enqueue(path); if (old.Count > 60) { var o = old.Dequeue(); if (jobs.TryGetValue(o, out var g) && g.done) { if (g.clip) Object.Destroy(g.clip); jobs.Remove(o); } else old.Enqueue(o); } } }
    public static bool Ready(string path, out AudioClip c) { Want(path); var j = jobs[path]; c = j.clip; return j.done; }
#else
    public static void Want(string path) { }
    public static bool Ready(string path, out AudioClip c) { c = Resources.Load<AudioClip>(path); if (!c) Debug.LogError("no sound " + path); return true; }
#endif
}
