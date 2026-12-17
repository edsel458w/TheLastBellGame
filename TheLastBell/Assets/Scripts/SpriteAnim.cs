using UnityEngine;
using UnityEngine.UI;

// Plays Aseprite frames on a UI Image: all frames once, then loops from `loopFrom`. Restarts each time it is shown.
[RequireComponent(typeof(Image))]
public class SpriteAnim : MonoBehaviour
{
    public Sprite[] frames;
    public float[] seconds; // per frame, from the Aseprite frame durations
    public int loopFrom;

    Image img;
    int i;
    float t;

    void OnEnable()
    {
        img = GetComponent<Image>();
        i = 0; t = 0;
        if (frames != null && frames.Length > 0) img.sprite = frames[0];
    }

    void Update()
    {
        if (frames == null || frames.Length == 0) return;
        t += Time.unscaledDeltaTime;
        while (t >= seconds[i])
        {
            t -= seconds[i];
            i = i + 1 < frames.Length ? i + 1 : loopFrom;
            img.sprite = frames[i];
        }
    }
}
