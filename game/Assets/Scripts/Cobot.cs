using UnityEngine;
/// A desk-mounted robot arm that types. Two-link inverse kinematics, and a lot of confidence.
public class Cobot : MonoBehaviour
{
    public Transform turret, upper, fore, hand;
    public Vector3 keys;           // centre of the keyboard, in this arm's space
    public float speed = 1;
    public static int Mode;        // 0 typing, 1 applause, 2 slumped
    const float A = .34f, B = .30f, H = .185f;
    Vector3 at, to; float next, seed;
    void Start() { seed = Random.value * 9; at = to = keys + Vector3.up * .1f; }
    void Update()
    {
        next -= Time.deltaTime * speed;
        if (next <= 0) { next = Random.Range(.09f, .26f); if (Random.value < .06f) next += Random.Range(.6f, 2.2f); to = keys + new Vector3(Random.Range(-.17f, .17f), 0, Random.Range(-.045f, .045f)); }
        Vector3 goal = to + Vector3.up * (next > .07f ? .035f : 0);
        if (Mode == 1) goal = keys + new Vector3(Mathf.Sign(transform.localPosition.x) * -.03f + Mathf.Sin(Time.time * 17 + seed) * .07f, .34f, .05f);
        if (Mode == 2) goal = keys + Vector3.up * .02f;
        at = Vector3.Lerp(at, goal, 1 - Mathf.Exp(-22 * Time.deltaTime));
        var flat = new Vector2(at.x, at.z); float yaw = Mathf.Atan2(flat.x, flat.y);
        float x = flat.magnitude, y = at.y + .17f - H;            // the gripper hangs straight down
        float d = Mathf.Clamp(Mathf.Sqrt(x * x + y * y), .08f, A + B - .004f), lift = Mathf.Atan2(y, x);
        float s = Mathf.Acos(Mathf.Clamp((A * A + d * d - B * B) / (2 * A * d), -1, 1)), e = Mathf.Acos(Mathf.Clamp((A * A + B * B - d * d) / (2 * A * B), -1, 1));
        float pitch = 90 - (lift + s) * Mathf.Rad2Deg, bend = 180 - e * Mathf.Rad2Deg;
        turret.localRotation = Quaternion.Euler(0, yaw * Mathf.Rad2Deg, 0); upper.localRotation = Quaternion.Euler(pitch, 0, 0); fore.localRotation = Quaternion.Euler(bend, 0, 0); hand.localRotation = Quaternion.Euler(180 - pitch - bend, 0, 0);
    }
}
