using UnityEngine;
using UnityEngine.Rendering.Universal;

// "Lampu berkedip" from the storyline: the light now and then drops for a moment.
[RequireComponent(typeof(Light2D))]
public class LightFlicker : MonoBehaviour
{
    [SerializeField] float dim = 0.35f; // fraction of normal intensity while flickering

    Light2D l;
    float normal, next;
    bool off;

    void Awake() { l = GetComponent<Light2D>(); normal = l.intensity; }

    void Update()
    {
        if (Time.time < next) return;
        off = !off && Random.value < 0.6f;
        l.intensity = off ? normal * dim : normal;
        next = Time.time + (off ? Random.Range(0.05f, 0.15f) : Random.Range(0.8f, 4f));
    }
}
