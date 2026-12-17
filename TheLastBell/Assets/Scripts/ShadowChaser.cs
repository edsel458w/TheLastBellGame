using UnityEngine;

// Scripted chase from the storyline: appears on a trigger, runs along a straight line at constant speed, no pathfinding.
// Raka walks (2.5) slower than `speed`, but runs (5) faster.
[RequireComponent(typeof(SpriteRenderer))]
public class ShadowChaser : MonoBehaviour
{
    [SerializeField] Sprite[] walkFrames;   // sosokhitam_spritesheet_1..3
    [SerializeField] Sprite attackFrame;    // sosokhitam_spritesheet_4
    public float speed = 3f, catchDistance = 1.4f;
    public System.Func<bool> canCatch; // null = always; Area 4 returns false while Raka hides

    SpriteRenderer sr;
    RakaController raka;
    int dir = 1;
    bool running, caught;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        raka = FindAnyObjectByType<RakaController>();
        sr.enabled = false;
    }

    public void Show(int direction) // visible but still
    {
        dir = direction; sr.enabled = true;
        sr.flipX = dir < 0; // sprites are drawn facing right
        sr.sprite = walkFrames[0];
    }

    public void Begin(int direction) { Show(direction); running = true; }

    public void Stop() { running = false; sr.enabled = false; }
    public void Freeze() => running = false; // stays visible where it is

    void FixedUpdate()
    {
        if (!running || caught) return;
        transform.Translate(dir * speed * Time.fixedDeltaTime, 0, 0);
        sr.sprite = walkFrames[(int)(Time.time * 6) % walkFrames.Length];
        if (Mathf.Abs(raka.transform.position.x - transform.position.x) < catchDistance && (canCatch == null || canCatch()))
        {
            caught = true;
            sr.sprite = attackFrame;
            raka.Frozen = true;
            GameUI.I.GameOver();
        }
    }
}
