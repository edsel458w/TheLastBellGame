using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

// Adegan 5 (klimaks): petunjuk terakhir, lampu merah berkedip, sosok hitam mengejar Raka ke pintu ruang penyimpanan.
// Adegan 6 (plot twist): kilas balik di depan pintu; sosok itu kembali menjadi Nara.
// Adegan 7 (akhir): Raka berhenti lari, membuka pintu, meminta maaf; Nara menghilang, bel terakhir, layar hitam.
public class Area5Director : MonoBehaviour
{
    [SerializeField] SpriteRenderer area;
    [SerializeField] ShadowChaser shadow;
    [SerializeField] Light2D globalLight;
    [SerializeField] LightFlicker flicker;  // off until the chase
    [SerializeField] Sprite noteSprite;     // properti_the_last_bell_27
    [SerializeField] Sprite[] naraFrames;   // nara_spritesheet_5,4,3,0: the shadow turning back into Nara

    RakaController raka;
    bool remembered, chasing, atDoor, opened;
    float doorX;

    void Start()
    {
        raka = FindAnyObjectByType<RakaController>();
        GameUI.I.BeginScene();
        flicker.enabled = false;

        raka.transform.position = Game.P(area, 40, 226);
        raka.Face(1);
        shadow.transform.position = Game.P(area, -10, 226);
        doorX = Game.P(area, 515, 226).x;

        GameUI.I.Say(new[] { "Lorong itu tampak berubah. Dindingnya hangus dan api menyala di sepanjang lorong." });

        var note = Game.Prop("Kertas", noteSprite, area, 150, 227);
        Game.Make("Kertas", Game.P(area, 150, 226), 1.5f, "[E] Periksa", () => Remember(note.gameObject), () => !remembered);
        Game.Make("Pintu", Game.P(area, 515, 226), 2f, "[E] Buka pintu", OnDoor, () => !chasing && !opened);
    }

    void Remember(GameObject note)
    {
        remembered = true;
        Destroy(note);
        GameUI.I.Say(new[]
        {
            "Sobekan kertas yang hangus. Masih terbaca: \"Raka & Nara\".",
            "Ingatan Raka kembali: malam kebakaran itu, dan pertengkarannya dengan Nara.",
        }, () =>
        {
            globalLight.color = new Color(1f, 0.35f, 0.3f); // lampu merah berkedip
            flicker.enabled = true;
            GameUI.I.Say(new[] { "Sosok hitam itu kembali, mengejarnya menuju ruang penyimpanan!" },
                () => { chasing = true; shadow.Begin(1); });
        });
    }

    void Update()
    {
        if (!chasing || raka.transform.position.x < doorX - 1.5f) return;
        chasing = false; atDoor = true;
        shadow.Freeze();
        StartCoroutine(Flashback());
    }

    IEnumerator Flashback()
    {
        raka.Frozen = true;
        yield return GameUI.I.Fade(0.85f, 0.6f);
        yield return Say(
            "(Kilas balik: dua anak, sebuah pintu yang tertutup, lorong sekolah yang dipenuhi asap.)",
            "Raka ingat. Malam itu ia mengunci Nara di ruang penyimpanan sebagai lelucon.",
            "Lalu terjadi kebakaran, dan Nara tidak berhasil keluar.",
            "Sosok yang mengejarnya selama ini... adalah Nara.");
        var sr = shadow.GetComponent<SpriteRenderer>();
        sr.sprite = naraFrames[0]; // swap while the screen is dark: Nara's sheet is smaller than the shadow's, so the size change is hidden
        yield return GameUI.I.Fade(0f, 0.6f);

        flicker.enabled = false;
        globalLight.color = Color.white;
        foreach (var f in naraFrames) { sr.sprite = f; yield return new WaitForSeconds(0.5f); }

        raka.Frozen = false;
        yield return Say("Sosok itu kini berdiri diam. Raka berhenti berlari.");
    }

    void OnDoor()
    {
        if (!remembered) GameUI.I.Say(new[] { "Raka merasa ada sesuatu di lorong ini yang ia lupakan." });
        else if (atDoor) { opened = true; StartCoroutine(Ending()); }
    }

    IEnumerator Ending()
    {
        var glow = new GameObject("CahayaPintu").AddComponent<Light2D>();
        glow.lightType = Light2D.LightType.Point;
        glow.transform.position = Game.P(area, 515, 190);
        glow.color = new Color(1f, 0.92f, 0.75f); glow.pointLightOuterRadius = 7f; glow.intensity = 0f;
        for (float t = 0; t < 1.5f; t += Time.deltaTime) { glow.intensity = t; yield return null; }

        yield return Say("Raka membuka pintu ruang penyimpanan. Cahaya lembut muncul dari dalam.", "\"Maafkan aku, Nara.\"");

        var sr = shadow.GetComponent<SpriteRenderer>();
        for (float t = 0; t < 2f; t += Time.deltaTime) { sr.color = new Color(1, 1, 1, 1 - t / 2f); yield return null; }
        sr.enabled = false;

        yield return Say("(Bel sekolah berbunyi untuk terakhir kalinya.)");
        GameUI.I.End("Kali ini, pintunya sudah terbuka.");
    }

    static IEnumerator Say(params string[] lines)
    {
        bool done = false;
        GameUI.I.Say(lines, () => done = true);
        yield return new WaitUntil(() => done);
    }
}
