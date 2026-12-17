using UnityEngine;

// Adegan 2: sosok hitam muncul di lorong (Chase 1). Raka lolos lewat pintu kelas (foto lama: Adegan 3, di Area1Director).
public class Area2Director : MonoBehaviour
{
    [SerializeField] SpriteRenderer area;
    [SerializeField] ShadowChaser shadow;

    RakaController raka;
    bool started, safe;
    float triggerX;

    void Start()
    {
        raka = FindAnyObjectByType<RakaController>();
        GameUI.I.BeginScene();

        raka.transform.position = Game.P(area, 500, 226);
        raka.Face(-1);
        shadow.transform.position = Game.P(area, -10, 226);
        triggerX = Game.P(area, 400, 226).x;

        // the chair Raka has to jump
        var chair = new GameObject("Kursi").AddComponent<BoxCollider2D>();
        chair.transform.position = Game.P(area, 268, 212);
        chair.size = new Vector2(1.1f, 1.75f);

        Game.Make("Pintu", Game.P(area, 203, 226), 2.5f, "[E] Buka pintu", OnDoor);
    }

    void Update()
    {
        if (started || raka.transform.position.x > triggerX) return;
        started = true;
        GameUI.I.Say(new[]
        {
            "Saat mencari jalan keluar, Raka melihat sosok hitam di ujung lorong.",
            "Sosok itu tiba-tiba berlari ke arahnya!",
        }, () => shadow.Begin(1));
    }

    void OnDoor()
    {
        if (!started) GameUI.I.Say(new[] { "Pintu ini terkunci." });
        else if (!safe)
        {
            safe = true;
            shadow.Stop();
            Game.EscapedChase1 = true;
            GameUI.I.Say(new[] { "Raka menerobos masuk ke kelas dan membanting pintu di belakangnya.", "Langkah itu berhenti." },
                () => GameUI.I.LoadScene("Area1_Kelas"));
        }
    }
}
