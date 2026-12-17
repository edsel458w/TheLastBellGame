using UnityEngine;

// Adegan 4 (Gudang): Raka memutar kaset, lampu berkedip, bayangan muncul di balik pintu,
// lalu Chase 2: sosok hitam menyusuri gudang; Raka harus jongkok di balik peti agar tidak tertangkap.
public class Area4Director : MonoBehaviour
{
    [SerializeField] SpriteRenderer area;
    [SerializeField] ShadowChaser shadow;
    [SerializeField] LightFlicker flicker; // off until the cassette plays
    [SerializeField] Sprite recorderSprite; // tape_recorder.png (frame 29 of properti.aseprite), on the floor between the shelves
    [SerializeField] Sprite crateSprite;   // properti_the_last_bell_12, drawn over the baked crate so Raka can hide behind it

    RakaController raka;
    bool played, chasing, escaped;
    float crateX, endX;

    void Start()
    {
        raka = FindAnyObjectByType<RakaController>();
        GameUI.I.BeginScene();
        flicker.enabled = false;

        raka.transform.position = Game.P(area, 470, 226);
        raka.Face(-1);
        shadow.transform.position = Game.P(area, 503, 226);
        crateX = Game.P(area, 348, 226).x;
        endX = Game.P(area, 20, 226).x;

        Game.Prop("Peti", crateSprite, area, 348, 227).sortingOrder = 20; // in front of Raka (10)
        GameUI.I.Say(new[] { "Raka membuka gembok pintu gudang dengan kunci dari ruang guru." });

        var tape = new GameObject("TapeRecorder").AddComponent<SpriteRenderer>();
        tape.sprite = recorderSprite; tape.sortingOrder = 1;
        tape.transform.position = Game.P(area, 236, 216f); // properti.aseprite frame 29, 22 px tall, bottom on the floor line (227)
        Game.Make("Tape", Game.P(area, 236, 226), 2f, "[E] Putar kaset", PlayCassette, () => !played);
        Game.Make("Peti", Game.P(area, 348, 226), 1.6f, "[C] Jongkok di balik peti", null, () => chasing);
        Game.Make("Pintu", Game.P(area, 503, 226), 2f, "[E] Keluar", OnDoor);

        shadow.canCatch = () => !(raka.Crouching && Mathf.Abs(raka.transform.position.x - crateX) < 1.3f);
    }

    void Update()
    {
        if (!chasing || shadow.transform.position.x > endX) return;
        chasing = false; escaped = true;
        shadow.Stop();
        GameUI.I.Say(new[] { "Langkah itu melewati Raka, lalu menghilang di ujung gudang." });
    }

    void PlayCassette()
    {
        played = true;
        GameUI.I.Say(new[]
        {
            "Sebuah tape recorder tua tergeletak di dekat rak.",
            "Raka memasukkan kaset dan menekan tombol play.",
            "(Kaset berdesis. Terdengar dua anak bertengkar, suaranya samar.)",
            "\"Aku cuma bercanda. Buka pintunya!\"",
        }, () =>
        {
            flicker.enabled = true;
            shadow.Show(-1);
            GameUI.I.Say(new[] { "Lampu berkedip. Bayangan muncul di balik pintu.", "Pintu gudang berderit terbuka..." },
                () => { chasing = true; shadow.Begin(-1); });
        });
    }

    void OnDoor()
    {
        if (!played) GameUI.I.Say(new[] { "Raka belum ingin pergi. Ia harus tahu isi kaset itu." });
        else if (!escaped) GameUI.I.Say(new[] { "Sosok itu menghalangi pintu!" });
        else if (Application.CanStreamedLevelBeLoaded("Area5_LorongTerbakar")) GameUI.I.LoadScene("Area5_LorongTerbakar");
        else GameUI.I.Say(new[] { "(Raka keluar dari gudang. Area 5 belum dibuat.)" });
    }
}
