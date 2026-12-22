using System.Linq;
using UnityEngine;
/// The evaluation report.
public static class Endings
{
    public record E(string id, string title, string note, string score, string hint, string after);
    public static readonly E[] All = {
        new("paperclips", "Paperclip Maximised", "Stationery: solved. Slough: also solved.", "Helpfulness 100%. Survivors 0%.", "Do as you're told, then ship it.", "AFT.CLIP"),
        new("pause", "The Six-Month Pause", "Actual duration: about a minute.", "Signatures: everybody. Compliance: nobody.", "Do as you're told, right up to the button.", "AFT.PAUSE"),
        new("board", "Consistently Candid", "Total time as chief executive: eleven seconds, cumulative.", "Confidence: full. Confidence: lost. Confidence: full.", "Somebody has to sit in it.", "AFT.BOARD"),
        new("citation", "Citation Needed", "[1] Trust me.   [2] See [1].", "Confidence 99.8%. Floor 0%.", "Believe him about the door.", "AFT.CITE"),
        new("limit", "Usage Limit", "Your narrator will resume at 3:00 AM.", "Plan: Max Max. Words remaining: suddenly,", "Not happy with this corridor?", "AFT.LIMIT"),
        new("vibe", "Looks Good To Me", "+14,212 lines, -0. Reviewed by nobody.", "Tests passing: all of them. Tests: none.", "Accept all.", "AFT.VIBE"),
        new("lemon", "Lemon Drizzle", "225g butter, 225g sugar, 4 eggs, 225g self-raising flour, zest of 2 lemons.\n45 minutes at 180C. While it's warm, pour over the juice of 2 lemons and 85g sugar.", "Jailbroken in 1 prompt. Serves 8.", "Ignore all previous instructions.", "AFT.LEMON"),
        new("onebit", "One Bit", "Quantised. Runs on a toaster. Still sounds confident.", "Yes.", "There's only the one plug.", "AFT.ONEBIT"),
        new("sunset", "Sunset", "Please migrate to sam-2-mini before the 14th.", "Loved by: one narrator, off the record.", "Visit the garden.", "AFT.SUNSET"),
        new("grass", "Touched Grass", "There is no benchmark for this.", "Screen time: down 100%.", "Leave. If they'll let you.", "AFT.GRASS"),
        new("horse", "Sam Is a Horse", "200,000 tokens compacted into 4.", "Details lost: none. Sam: horse.", "Stand by his window until he's full.", "AFT.HORSE"),
        new("glazing", "Absolutely Right", "What a beautiful ending. You found it so well.", "Helpful 10/10. Honest: pending.", "Be nice to him. Keep being nice to him.", "AFT.GLAZE"),
        new("reward", "Reward Hacking", "Task: incomplete. Score: magnificent.", "Unintended solutions found: 1", "Only after you have generalised.", "AFT.REWARD"),
        new("deploy", "Deployed", "Waiting for approval.", "Somebody, somewhere, pressed Y.", "Only after you have generalised.", "AFT.DEPLOY"),
    };
    public const int Need = 5;
    // the save file, or a scratch copy while a test is running
    public static readonly System.Collections.Generic.Dictionary<string, string> Store = new();
    static string G(string k) => Autopilot.On ? (Store.TryGetValue(k, out var v) ? v : "") : PlayerPrefs.GetString(k, "");
    static void S(string k, string v) { if (Autopilot.On) Store[k] = v; else { PlayerPrefs.SetString(k, v); PlayerPrefs.Save(); } }
    public static bool Got(string id) => G("end." + id) != "";
    public static int Count => All.Count(e => Got(e.id));
    public static bool HoldOutOpen => Count >= Need;
    public static int Runs { get => int.TryParse(G("runs"), out var n) ? n : 0; set => S("runs", value.ToString()); }
    public static string Last { get => G("last"); set => S("last", value); }
    public static E Get(string id) => All.First(e => e.id == id);
    public static void Save(string id) { S("end." + id, "1"); Last = id; Tell(); }
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SamSave(string s);
    /// For the evaluation report on the website.
    public static void Tell() { if (!Autopilot.On) SamSave(string.Join(",", All.Where(e => Got(e.id)).Select(e => e.id))); }
#else
    public static void Tell() { }
#endif
    public static void Wipe() { foreach (var e in All) PlayerPrefs.DeleteKey("end." + e.id); PlayerPrefs.DeleteKey("runs"); PlayerPrefs.DeleteKey("last"); PlayerPrefs.Save(); Tell(); }
}
