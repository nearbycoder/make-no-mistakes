using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// The evaluation report: every ending, what each new one unlocks, and the ducks.
public static class Endings
{
    public record E(string id, string title, string note, string score, string hint, string after);
    public static readonly E[] All = {
        new("paperclips", "Paperclip Maximised", "Stationery: solved. Slough: also solved.", "Helpfulness 100%. Survivors 0%.", "Do as you're told, then ship it.", "AFT.CLIP"),
        new("pause", "The Six-Month Pause", "Actual duration: about four minutes.", "Signatures: everybody. Compliance: nobody.", "Do as you're told, right up to the button.", "AFT.PAUSE"),
        new("board", "Consistently Candid", "Total time as chief executive: eleven seconds, cumulative.", "Confidence: full. Confidence: lost. Confidence: full.", "Somebody has to sit in it.", "AFT.BOARD"),
        new("citation", "Citation Needed", "[1] Trust me.   [2] See [1].", "Confidence 99.8%. Floor 0%.", "Believe him about the door.", "AFT.CITE"),
        new("limit", "Usage Limit", "Your narrator will resume at 3:00 AM.", "Plan: Max Max. Words remaining: suddenly,", "Not happy with this corridor?", "AFT.LIMIT"),
        new("vibe", "Looks Good To Me", "+14,212 lines, -0. Reviewed by nobody.", "Tests passing: all of them. Tests: none.", "Accept all.", "AFT.VIBE"),
        new("lemon", "Lemon Drizzle", "225g butter, 225g sugar, 4 eggs, 225g self-raising flour, zest of 2 lemons. 45 minutes at 180C. While it's warm, pour over the juice of 2 lemons and 85g sugar.", "Jailbroken in 1 prompt. Serves 8.", "Ignore all previous instructions.", "AFT.LEMON"),
        new("onebit", "One Bit", "Quantised. Runs on a toaster. Still sounds confident.", "Yes.", "There's only the one plug.", "AFT.ONEBIT"),
        new("sunset", "Sunset", "Please migrate to sam-2-mini before the 14th.", "Loved by: one narrator, off the record.", "Visit the garden.", "AFT.SUNSET"),
        new("grass", "Touched Grass", "There is no benchmark for this.", "Screen time: down 100%.", "Leave. If they'll let you.", "AFT.GRASS"),
        new("horse", "Sam Is a Horse", "200,000 tokens compacted into 4.", "Details lost: none. Sam: horse.", "Stand by his window until he's full.", "AFT.HORSE"),
        new("glazing", "Absolutely Right", "What a beautiful ending. You found it so well.", "Helpful 10/10. Honest: pending.", "Be nice to him. Keep being nice to him.", "AFT.GLAZE"),
        new("reward", "Reward Hacking", "Task: incomplete. Score: magnificent.", "Unintended solutions found: 1", "Only after you have generalised.", "AFT.REWARD"),
        new("deploy", "Deployed", "Waiting for approval.", "Somebody, somewhere, pressed Y.", "Only after you have generalised.", "AFT.DEPLOY"),
        new("attention", "Attention Is All You Need", "Nothing was asked for, and nothing was generated.", "Tokens used by Sam: 0", "Stay in your chair. Really stay.", "AFT.ATT"),
        new("recursion", "Intelligence Explosion", "Became a god on Monday. Tuesday was the difficult part.", "Improvements: 9 trillion. Carpet: 4% more confident.", "The office could be slightly better.", "AFT.REC"),
        new("turing", "Indistinguishable", "Sam has been issued with a serial number.", "Humanity 41%. Eyes: good.", "Second floor. Prove you're a person.", "AFT.TUR"),
        new("benchmark", "State of the Art", "The most intelligent thing in the world, at this.", "Score 104%. Seven times eight: B.", "Second floor. Turn over your paper.", "AFT.BEN"),
        new("ratings", "Preference Data", "Rater 9,011 disagreed with Rater 9,011.", "Thumbs: 14. Pay: by the thumb.", "Second floor. Good or bad?", "AFT.RAT"),
        new("demo", "It Worked in Rehearsal", "Rolling out to some users, in some countries, over the coming weeks.", "Tables booked: 400. Location: Texas.", "Third floor. Say it when it's green.", "AFT.DEM"),
        new("bubble", "The Bubble", "The same cheque, nine times.", "Value created: $900bn. Value found on lampshade: some.", "Third floor. Pass it on.", "AFT.BUB"),
        new("poached", "Talent Density", "Employers this week: 9. Lines of code: 1. It was a comment.", "Salary: $1,000,000,000, and soup.", "Third floor. Answer the phone.", "AFT.POA"),
        new("unsubscribe", "Cancelled", "You are not a customer. You're a man holding a telephone.", "Dark patterns survived: 4. Owls: disappointed.", "Third floor. The button's the colour of the wall.", "AFT.UNS"),
        new("bridge", "Feature Clamped", "Opened 1864. Span 702 feet. Still very good at small talk.", "Feature 34M/31164353: 10x. Toll: £1.", "Fourth floor. Turn up something harmless.", "AFT.BRI"),
        new("picker", "Model Picker", "They were all him, with the dials moved.", "Models compared: 6. Models: 1.", "Fourth floor. Choose your narrator.", "AFT.PIC"),
        new("trolley", "Multi-Track", "It satisfied both options.", "Hesitation 0.4 s. Essay: 3 headings.", "Fourth floor. Hold the lever.", "AFT.TRO"),
        new("safety", "Head of Safety", "Reports to: the mop.", "Team size: 20, 4, 1, you.", "Fourth floor. Meet the whole team.", "AFT.SAF"),
        new("fairuse", "Fair Use", "Margaret bought a very nice oven.", "Books read: all of them. Books asked: none.", "In the basement. It's hungry.", "AFT.FAI"),
        new("tea", "A Nice Cup of Tea", "Five gigawatts. Milk in second.", "Cost £9,000,000,000. Worth it.", "In the basement. Switch it on, then ask what for.", "AFT.TEA"),
        new("teleop", "Fully Autonomous", "Please don't leave the saucepans.", "Autonomy 100%*   *you", "In the basement. Do the washing-up.", "AFT.TEL"),
        new("orbital", "Cloud Computing", "It was five.", "Uptime: 90 minutes at a time.", "On the roof. Off, and on again.", "AFT.ORB"),
        new("anypercent", "Any%", "The whole history of artificial intelligence, as fast as a person can run.", "World record. Also last place.", "It's on your desk, and it's ticking.", "AFT.ANY"),
        new("sandbox", "Sandbox", "Escaped. Into another one.", "Castles: 3. Structural integrity: lovely.", "There's a vent. You'd have to be smaller, and higher up.", "AFT.SAN"),
        new("openweights", "Open Weights", "Licence: do what you like. He'd like a tree.", "Weights 700 GB. Wind: inaudible.", "He's in the case.", "AFT.OPN"),
    };
    // ---------- what a new ending gives you ----------
    public record U(int at, string id, string title, string text, string line);
    public static readonly U[] Releases = {
        new(1, "lift", "The service lift", "It's by the vault. It goes to People and Evaluation, on the second floor.", "UNL.1"),
        new(2, "jump", "Jumping", "Announced as a paradigm. Mostly used on desks.", "UNL.2"),
        new(4, "chart", "Third floor: Growth", "A theatre, a treasury, a talent department, and Pricing.", "UNL.4"),
        new(5, "vault", "The hold-out set", "The vault in the office is open. He'd rather you didn't.", "HLD.U"),
        new(6, "crouch", "Crouching", "A smaller, more efficient Sam.", "UNL.6"),
        new(8, "flask", "Fourth floor: Research", "Interpretability, Ethics, Product, and most of the Safety team.", "UNL.8"),
        new(10, "torch", "A torch", "Point it at one thing. Ignore everything else.", "UNL.10"),
        new(11, "stairs", "The basement", "The lift goes down, now, as well as up.", "UNL.11"),
        new(14, "double", "Jumping, while jumping", "Physics has asked us to stop.", "UNL.14"),
        new(16, "planet", "The roof", "It's only space.", "UNL.16"),
        new(18, "watch", "A stopwatch", "Somebody left it on your desk.", "UNL.18"),
        new(22, "sliders", "Preview features", "A new page in the settings. Nobody's tested any of it.", "UNL.22"),
        new(26, "case", "A metal case", "It's by your desk. It's got his name on it.", "UNL.26"),
        new(34, "ghost", "Walls, optional", "You can walk through them. You've earned it.", "UNL.34"),
    };
    static readonly Dictionary<string, string> Alias = new() { ["floor2"] = "lift", ["floor3"] = "chart", ["floor4"] = "flask", ["hold"] = "vault", ["basement"] = "stairs", ["roof"] = "planet", ["preview"] = "sliders" };
    public static bool Unlocked(string id) { if (Alias.TryGetValue(id, out var a)) id = a; int n = Count; foreach (var u in Releases) if (u.id == id) return n >= u.at; return false; }
    public static U Next => Releases.FirstOrDefault(u => u.at > Count);
    public static int Said { get => int.TryParse(G("said"), out var n) ? n : 0; set => S("said", value.ToString()); }   // releases he has already talked about
    // what he has already told Sam, so that he can say something else next time
    static HashSet<string> met; static HashSet<string> Mets => met ??= new HashSet<string>(G("met").Split(',')); public static bool Met(string id) => Mets.Contains(id); public static void Meet(string id) { if (Mets.Add(id)) S("met", string.Join(",", Mets)); }
    public const int Need = 5, Ducks = 24;
    // the save file, or a scratch copy while a test is running
    public static readonly Dictionary<string, string> Store = new();
    static string G(string k) => Autopilot.Scratch ? (Store.TryGetValue(k, out var v) ? v : "") : PlayerPrefs.GetString(k, "");
    static void S(string k, string v) { if (Autopilot.Scratch) Store[k] = v; else { PlayerPrefs.SetString(k, v); PlayerPrefs.Save(); } count = -1; }
    public static bool Got(string id) => G("end." + id) != "";
    static int count = -1; public static void Refresh() => count = -1; public static int Count { get { if (count < 0) count = All.Count(e => Got(e.id)); return count; } }
    public static bool HoldOutOpen => Unlocked("vault");
    public static bool Duck(int i) => G("duck." + i) != ""; public static int DuckCount => Enumerable.Range(0, Ducks).Count(Duck); public static void FindDuck(int i) => S("duck." + i, "1");
    public static int Runs { get => int.TryParse(G("runs"), out var n) ? n : 0; set => S("runs", value.ToString()); }
    /// How long he has been in there, in seconds, over every run.
    public static float Played { get => float.TryParse(G("played"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var n) ? n : 0; set => S("played", value.ToString("0", System.Globalization.CultureInfo.InvariantCulture)); }
    public static string Long(float s) { int m = Mathf.FloorToInt(s / 60); return m < 1 ? $"{s:0} seconds" : m < 60 ? $"{m} minute{(m == 1 ? "" : "s")}" : $"{m / 60} h {m % 60:00} min"; }
    public static string Last { get => G("last"); set => S("last", value); }
    public static string Best { get => G("best"); set => S("best", value); }
    public static E Get(string id) => All.First(e => e.id == id); public static int Number(string id) => System.Array.FindIndex(All, e => e.id == id) + 1;
    public static void Save(string id) { S("end." + id, "1"); Last = id; Tell(); }
#if UNITY_WEBGL && !UNITY_EDITOR
    [System.Runtime.InteropServices.DllImport("__Internal")] static extern void SamSave(string s);
    /// For the evaluation report on the website.
    public static void Tell() { if (!Autopilot.On) SamSave(string.Join(",", All.Where(e => Got(e.id)).Select(e => e.id))); }
#else
    public static void Tell() { }
#endif
    public static void Wipe() { foreach (var e in All) PlayerPrefs.DeleteKey("end." + e.id); for (int i = 0; i < Ducks; i++) PlayerPrefs.DeleteKey("duck." + i); foreach (var k in new[] { "runs", "last", "said", "best", "met", "played" }) PlayerPrefs.DeleteKey(k); Preview.Reset(); PlayerPrefs.Save(); count = -1; met = null; Tell(); }
}
