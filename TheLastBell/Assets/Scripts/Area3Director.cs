using UnityEngine;

// Area 3 (Ruang Guru): cari kunci gudang. Gudang (Area 4) hanya bisa dibuka dengan kunci ini.
public class Area3Director : MonoBehaviour
{
    [SerializeField] SpriteRenderer area;
    [SerializeField] Sprite keySprite;      // cut out of the area art so it can disappear when taken
    [SerializeField] Sprite cassetteSprite; // properti_the_last_bell_25 (the baked one was removed from the art)

    void Start()
    {
        var raka = FindAnyObjectByType<RakaController>();
        GameUI.I.BeginScene();
        raka.transform.position = Game.P(area, 480, 226);
        raka.Face(-1);

        if (!Game.HasGudangKey)
            GameUI.I.Say(new[] { "Raka masuk ke ruang guru. Gelap dan sunyi, hanya suara hujan yang terdengar." });

        Game.Make("Catatan", Game.P(area, 121, 226), 1.2f, "[E] Baca catatan", () => GameUI.I.Say(new[]
        {
            "Sebuah catatan di meja guru:",
            "\"Gudang tetap dikunci sejak malam kebakaran. Kuncinya disimpan di meja ini.\"",
        }));

        // Adegan 4: "Raka menemukan kaset" (it is played later, in the Gudang)
        if (!Game.HasCassette)
        {
            var tape = Game.Prop("Kaset", cassetteSprite, area, 75, 193);
            Game.Make("Kaset", Game.P(area, 75, 226), 1.5f, "[E] Ambil kaset",
                () => GameUI.I.Say(new[] { "Sebuah kaset tua tanpa label.", "Raka menyimpannya." },
                    () => { Game.HasCassette = true; Destroy(tape.gameObject); }),
                () => !Game.HasCassette);
        }

        if (!Game.HasGudangKey)
        {
            var key = new GameObject("KunciGudang").AddComponent<SpriteRenderer>();
            key.sprite = keySprite; key.sortingOrder = 1;
            key.transform.position = Game.P(area, 106, 188.5f);
            Game.Make("Kunci", Game.P(area, 106, 226), 1.2f, "[E] Ambil kunci",
                () => GameUI.I.Say(new[] { "Sebuah kunci kecil berlabel \"GUDANG\".", "Raka mengambilnya." },
                    () => { Game.HasGudangKey = true; Destroy(key.gameObject); }),
                () => !Game.HasGudangKey);
        }

        Game.Make("Pintu", Game.P(area, 512, 226), 2.5f, "[E] Keluar", () =>
        {
            if (!Game.HasGudangKey || !Game.HasCassette) GameUI.I.Say(new[] { "Raka merasa masih ada yang harus ia temukan di ruangan ini." });
            else if (Application.CanStreamedLevelBeLoaded("Area4_Gudang")) GameUI.I.LoadScene("Area4_Gudang");
            else GameUI.I.Say(new[] { "(Dengan kunci gudang di tangan, Raka kembali ke lorong. Area 4 belum dibuat.)" });
        });
    }
}
