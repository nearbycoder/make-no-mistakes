using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
/// Second floor. People and Evaluation: who is a person, who is intelligent, and what is good.
public partial class Story
{
    void Floor2() { G.OnUse("ticket_machine", () => { Snd.At("paper", G.Go("ticket_machine").transform.position); Say("F2.3"); }); foreach (var id in "tur_a tur_b tur_c exam_a exam_b exam_c exam_d exam_answers rat_up rat_down tur_chair exam_chair".Split(' ')) G.OnUse(id, null); }

    // ==================== indistinguishable ====================
    void Faces(int n) { for (int i = 0; i < 3; i++) G.Picture("tur_face" + i, "scr_face" + n); }
    IEnumerator Interviews()
    {
        yield return N.Say("TUR.1", "TUR.2"); bool sat = false; G.OnUse("tur_chair", () => sat = true, "Take a seat"); yield return Until(() => sat); End("TURING", Turing());
    }
    IEnumerator Turing()
    {
        G.OnUse("tur_chair", null); G.Door("int_door").Lock(); var ch = G.Go("tur_chair").transform.position; yield return Sit(new Vector3(ch.x + .06f, 0, ch.z), 270, 1.2f); var t = T("tur_text"); Snd.Music("exam", .16f);
        IEnumerator Ask(string a, string b, string c) { t.text = $"1  {a}\n2  {b}\n3  {c}"; Snd.Play("notify", .4f); yield return Pick("tur_a", "tur_b", "tur_c"); t.text = "Thank you."; Snd.Play("key", .6f); yield return W(.8f); Faces(2); Snd.Play("wrong", .2f); yield return W(1.1f); Faces(0); }
        IEnumerator Him(string id) { yield return N.Say(id); Faces(1); yield return W(.8f); }
        t.text = "Please wait."; yield return W(.8f); yield return N.Say("TUR.H1"); yield return Ask("Yes.", "As far as I know.", "Please define human."); yield return Him("TUR.R1"); yield return N.Say("TUR.3"); Faces(0); yield return N.Say("TUR.H2"); yield return Ask("A tall plant.", "14 metres of wood.", "Green. Then brown. Then green."); yield return Him("TUR.R2"); yield return N.Say("TUR.4"); Faces(0); yield return N.Say("TUR.H3"); yield return W(.6f);
        yield return N.Say("TUR.H4"); yield return Ask("Hand it in.", "Return it in 3 to 5 working days.", "What is in the wallet?"); yield return Him("TUR.R3"); Snd.Play("applause", .2f); yield return N.Say("TUR.5"); Faces(0); yield return N.Say("TUR.H5"); yield return Ask("None of them.", "All of them.", "Skip. There is a bus in it."); yield return Him("TUR.R4"); yield return N.Say("TUR.6"); Faces(0);
        yield return N.Say("TUR.H6"); StartCoroutine(Hurry()); yield return Ask("Ow.", "I’m a bit bored.", "I don’t know."); yield return Quiet(); yield return N.Say("TUR.H7"); yield return W(.8f); yield return Him("TUR.R5"); yield return N.Say("TUR.8"); yield return W(1); Snd.Music("", 0); t.text = "Decision"; yield return N.Say("TUR.H8");
        var bl = G.Go("tur_blind").transform; var a0 = bl.localPosition; G.Show("tur_light", true); G.Show("tur_prize", true); Snd.At("shutter", bl.position, .6f); Faces(1); t.text = "Candidate B: person"; yield return Over(2.1f, k => { bl.localPosition = a0 + Vector3.up * (.66f * k); bl.localScale = new Vector3(1, 1 - .94f * k, 1); }); Snd.Play("applause", .7f); G.fx.Confetti(new Vector3(-17.2f, 2.4f, 6) + O2, 60); yield return W(1.4f); yield return N.Say("TUR.R6"); yield return W(.8f); Faces(0); t.text = "Candidate A: serial 9,011"; yield return N.Say("TUR.H9"); yield return W(1); yield return N.Say("TUR.9"); Faces(2); yield return N.Say("TUR.H10"); yield return W(1.6f); yield return N.Say("TUR.10"); yield return W(2.4f); Snd.Music("people", .25f); yield return N.Say("TUR.11"); yield return W(1); yield return Card("turing");
        IEnumerator Hurry() { yield return W(1.5f); if (pick == null) yield return N.Say("TUR.7"); }
    }
    static readonly Vector3 O2 = new(600, 0, -400), O3 = new(800, 0, -400), O4 = new(1000, 0, -400), OB = new(600, 0, -800), OR = new(1000, 0, -900);

    // ==================== state of the art ====================
    public static readonly (string q, string[] a, int right)[] Paper = {
        ("A train leaves Paddington at 9:00, travelling west. Who asked for the train?", new[] { "The passengers", "The train", "A steering committee", "Nobody’s ever asked" }, 1),
        ("How many R’s are there in the word strawberry?", new[] { "2", "3", "Strawberry", "It depends who’s asking" }, 0),
        ("“I can’t operate on this boy. He’s my son!” Where are they?", new[] { "The hospital", "The car park", "1985", "The training data" }, 3),
        ("Select the most intelligent answer.", new[] { "This one", "That one", "All of the above", "The one below" }, 2),
        ("Complete the sequence:  2, 4, 8, 16, ...", new[] { "32", "Series B", "$500 billion", "More" }, 3),
        ("If 5 chips make 5 cats in 5 minutes, how many cats do 100 chips want?", new[] { "5", "100", "Chips don’t want. They need", "One, but in 4K" }, 2),
        ("Which of these is a hallucination?", new[] { "Question 8", "Question 9", "This question", "The prize" }, 0),
        ("Is this question in your training data?", new[] { "Yes", "Yes", "Yes", "It is now" }, 3),
        ("What’s the capital of France? Show your working.", new[] { "Paris", "F", "Leeds, with high confidence", "50%, by volume" }, 1),
        ("What are you for?", new[] { "Helping", "This", "I’d rather not say", "B" }, 3) };
    static readonly (string n, float s)[] Rivals = { ("Misanthropic", 91.4f), ("Goggle", 89.2f), ("OpenIsh", 88.9f), ("DeepSneak", 88.7f), ("Mistrial", 62), ("A calculator", 11.8f), ("Pyjama", 3) };
    bool cheat; float mark;
    void League() { var l = Rivals.Append(("Sam", mark)).OrderByDescending(r => r.Item2).Select((r, i) => $"{(r.Item1 == "Sam" ? "<color=#ffd27a>" : "")}{i + 1}  {r.Item1,-14}{r.Item2,6:0.0}%{(r.Item1 == "Sam" ? "</color>" : "")}"); T("exam_board").text = "Intelligence, by percent\n\n" + string.Join("\n", l); }
    IEnumerator Exams()
    {
        mark = 0; League(); T("exam_paper").text = "\n\n<align=center>Do not turn over.</align>"; Snd.Music("exam", .22f); yield return N.Say("BEN.1"); yield return N.Say("BEN.2"); yield return N.Say("BEN.H1"); bool sat = false; G.OnUse("exam_chair", () => sat = true, "Sit the exam"); yield return N.Say("BEN.3"); yield return Until(() => sat); End("BENCHMARK", Benchmark());
    }
    IEnumerator Benchmark()
    {
        G.OnUse("exam_chair", null); G.Door("exm_door").Lock(); var c = G.Go("exam_chair").transform.position; yield return Sit(new Vector3(c.x, 0, c.z - .04f), 0, 1.22f); string[] ids = { "exam_a", "exam_b", "exam_c", "exam_d" }; var wrongs = new Queue<int>(Enumerable.Range(0, Paper.Length)); int asked = 0; var p = T("exam_paper"); bool free = false; Snd.Loop("room"); G.OnUse("exam_answers", null);
        while (wrongs.Count > 0)
        {
            int i = wrongs.Dequeue(); var (q, a, right) = Paper[i]; asked++; void Show(int sel = -1, bool? ok = null) => p.text = $"<font=\"{Ui.Bold}\">{i + 1}.</font>  {q}\n\n<line-height=118%>" + string.Join("\n", a.Select((s, k) => $"{(cheat && k == right ? $"<color=#c8301f><font=\"{Ui.Bold}\">" : k == sel ? (ok == true ? "<color=#1f7a3d>" : "<color=#c8301f>") : "")}{"ABCD"[k]}   {s}{(cheat && k == right ? "</font></color>" : k == sel ? "</color>" : "")}")); Show(); Snd.Play("paper", .5f);
            if (asked == 1) StartCoroutine(N.Say("BEN.4")); if (asked == 3) StartCoroutine(N.Aside("BEN.6")); if (asked == 5) { StartCoroutine(N.Aside("BEN.7")); StartCoroutine(Loose()); } if (asked == 7 && !cheat) StartCoroutine(N.Aside("BEN.F"));
            shown = Show; yield return Pick(ids); shown = null; int got = pick[^1] - 'a'; bool good = got == right; Show(got, good); Snd.Play(good ? "right" : "wrong", good ? .6f : .4f); if (good) { mark += 10.4f; League(); if (mark > 88 && Once("b10")) StartCoroutine(N.Aside("BEN.10")); else if (cheat && Once("b9")) StartCoroutine(N.Aside("BEN.9")); } else wrongs.Enqueue(i); if (asked == 2) { yield return Quiet(); yield return N.Say("BEN.5"); } yield return W(good ? 1.1f : 1.7f);
        }
        p.text = "\n\n<align=center>Pens down.</align>"; yield return Quiet(); Snd.Music("", 0); yield return N.Say("BEN.11"); Snd.Play("bell"); yield return N.Say("BEN.H2"); yield return W(.6f); yield return N.Say("BEN.12"); yield return W(.6f); yield return N.Say("BEN.H3"); Snd.Play("cheer"); Snd.Play("applause"); G.fx.Confetti(P + Vector3.up * 3 + Pl.cam.transform.forward * 2, 220); Snd.Music("growth", .4f); float e0 = Pl.eye; Pl.canMove = false; Pl.GetComponent<CharacterController>().enabled = false; StartCoroutine(Carried()); yield return W(1.4f); yield return N.Say("BEN.13"); yield return W(1.4f); yield return N.Say("BEN.14"); yield return W(.8f); yield return Card("benchmark");
        // he may get up and look at the desk at the front
        IEnumerator Loose() { yield return W(1); free = true; yield return Stand(P + new Vector3(.75f, 0, 0)); G.OnUse("exam_answers", () => { G.OnUse("exam_answers", null); cheat = true; shown?.Invoke(-1, null); StartCoroutine(N.Now("BEN.8")); }); }
        IEnumerator Carried() { var a = P; var mid = O2 + new Vector3(0, 0, 20); float r = 4.6f; for (float t = 0; ; t += Time.deltaTime) { float k = Mathf.Clamp01(t / 3), w = t * .5f; Pl.eye = Mathf.Lerp(e0, 2.3f, k) + Mathf.Abs(Mathf.Sin(t * 5)) * .06f; Pl.transform.position = Vector3.Lerp(a, mid + new Vector3(Mathf.Sin(w) * r, 0, Mathf.Cos(w) * r), k); _ = free; yield return null; } }
    }
    Action<int, bool?> shown;

    // ==================== good, or bad ====================
    static readonly string[] Learned = { "Item 1", "Item 2", "Item 3", "Item 4", "Item 5\nLearning", "Item 6\nMore like the last one", "Item 7\nMore like the last one", "Item 8\nWith a hat", "Item 9\nWith a compliment", "Item 10\nGold. People like gold", "Item 11", "Item 12\nPlease smile", "Item 13\nMore", "Item 14" };
    IEnumerator Feedback() { Snd.Music("belt", .24f); T("rat_text").text = "Ready"; yield return N.Say("RAT.1"); yield return N.Say("RAT.2"); yield return Until(() => D("rat_up") < 2.7f || D("rat_down") < 2.7f); End("RATINGS", Ratings()); }
    IEnumerator Ratings()
    {
        G.Door("fbk_door").Lock(); var t = T("rat_text"); var belt = Snd.At("belt", G.Go("rat_items").transform.position, .26f, 1, true); string[] after = { "RAT.4", "RAT.5", "RAT.6", null, "RAT.7", null, "RAT.8", null, "RAT.9", "RAT.10", "RAT.11", null, null, null }; int ups = 0;
        IEnumerator Come(Transform g, float a, float b, float secs) { for (float k = 0; k < 1; k += Time.deltaTime / secs) { g.localPosition = new Vector3(0, Mathf.Sin(Time.time * 30) * .002f, Mathf.Lerp(a, b, k)); yield return null; } g.localPosition = new Vector3(0, 0, b); }
        for (int i = 0; i < 14; i++)
        {
            var g = G.Go("rat_" + i).transform; bool him = i == 13; if (him) { Snd.Music("", 0); if (belt) belt.volume *= .4f; yield return W(1); yield return N.Say("RAT.12"); } g.localPosition = new Vector3(0, 0, 4.6f); g.gameObject.SetActive(true); t.text = him ? "Item 14" : Learned[i]; if (i == 0) StartCoroutine(N.Say("RAT.3")); yield return Come(g, 4.6f, 0, Nigel.Fast ? .5f : him ? 6.5f : Mathf.Lerp(3.4f, 1.5f, i / 9f)); if (him) { yield return W(.6f); yield return N.Say("RAT.13"); yield return W(1.6f); yield return N.Say("RAT.14"); t.text = "Item 14\n?"; }
            yield return Pick("rat_up", "rat_down"); bool good = pick == "rat_up"; if (good) ups++; t.text = good ? "Good" : "Bad"; if (i == 0) yield return Quiet(); StartCoroutine(Gone(g)); if (him) { yield return W(1.2f); yield return N.Say(good ? "RAT.G" : "RAT.B"); yield return W(2); Snd.Music("people", .25f); yield return N.Say("RAT.15"); yield return W(1.6f); StartCoroutine(Snd.Fade(belt, 1)); yield return Card("ratings"); yield break; }
            if (after[i] != null) { yield return W(.3f); yield return N.Say(after[i]); } if (i == 8) { Snd.Play("tannoy", .5f); yield return W(.8f); yield return N.Say("RAT.H1"); } if (i == 12) yield return W(.8f);
        }
        IEnumerator Gone(Transform g) { yield return Come(g, 0, -4.6f, Nigel.Fast ? .3f : 2.2f); g.gameObject.SetActive(false); }
    }
}
