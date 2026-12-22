using UnityEngine;
/// One area of the level. Only the zone you are in and its neighbours are switched on.
public class Zone : MonoBehaviour
{
    public Bounds area;
    public string[] near = { };
    public Color ambient = new(.5f, .5f, .5f), fog = Color.black;
    public float fogDensity;
    public Material sky;
    public string step = "carpet", bed = "room";
    public float exposure; public bool sun; public GameObject[] own = { };   // lights that are only on while you are in here
}
