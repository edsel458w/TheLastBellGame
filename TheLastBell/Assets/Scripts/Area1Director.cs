using UnityEngine;

// Adegan 1: Raka terbangun di kelas (jam 18.13), ambil kunci, keluar ke lorong.
// Adegan 3: setelah lolos dari sosok hitam, Raka kembali ke kelas dan menemukan foto lama di atas meja.
public class Area1Director : MonoBehaviour
{
    [SerializeField] SpriteRenderer area;
    [SerializeField] Sprite keySprite;   // cut out of the area art so it can disappear when taken
    [SerializeField] Sprite photoSprite; // properti_the_last_bell_26

    void Start()
    {
        GameUI.I.BeginScene();
        bool back = Game.EscapedChase1;

        if (!Game.IntroDone)
        {
            Game.IntroDone = true;
            GameUI.I.Say(new[]
            {
                "Pesan dari: Nomor Tidak Dikenal (18:13)",
                "\"Kalau ingin tahu apa yang terjadi pada pukul 18.13, kembalilah ke sekolah. Pintu itu masih menunggumu.\"",
                "Raka terbangun sendirian di kelas. Sekolah sudah kosong sejak jam pulang. Ia tidak ingat bagaimana dirinya bisa berada di sana.",
            });
        }

        Game.Make("Jam", Game.P(area, 276, 226), 3.5f, "[E] Periksa jam", () => GameUI.I.Say(new[]
        {
            "Raka: \"Jam dindingnya mati di angka 18.13... Kenapa aku masih terjebak di sini?\"",
            "Lampu berkedip. Raka merasa waktu di ruangan ini berhenti.",
        }));

        if (!Game.HasClassKey)
        {
            var key = new GameObject("Kunci").AddComponent<SpriteRenderer>();
            key.sprite = keySprite; key.sortingOrder = 1;
            key.transform.position = Game.P(area, 411, 196.5f);
            Game.Make("Kunci", Game.P(area, 411, 226), 2.5f, "[E] Ambil kunci",
                () => GameUI.I.Say(new[] { "Sebuah kunci tergeletak di atas meja.", "Raka mengambilnya." },
                    () => { Game.HasClassKey = true; Destroy(key.gameObject); }),
                () => !Game.HasClassKey);
        }

        if (back)
        {
            var raka = FindAnyObjectByType<RakaController>();
            raka.transform.position = Game.P(area, 480, 226);
            raka.Face(-1);
            Game.Prop("Foto", photoSprite, area, 186, 201);
            Game.Make("Foto", Game.P(area, 186, 226), 1.5f, "[E] Periksa foto", OnPhoto);
            if (!Game.PhotoSeen) GameUI.I.Say(new[] { "Napas Raka tersengal. Sosok itu tidak mengikutinya masuk." });
        }

        Game.Make("Pintu", Game.P(area, 512, 226), 2.5f, "[E] Buka pintu", () =>
        {
            if (!Game.HasClassKey) GameUI.I.Say(new[] { "Pintunya terkunci.", "Mungkin ada kunci di suatu tempat di kelas ini." });
            else if (!back) GameUI.I.Say(new[] { "Kunci itu pas. Pintu kelas terbuka." }, () => GameUI.I.LoadScene("Area2_Lorong"));
            else if (!Game.PhotoSeen) GameUI.I.Say(new[] { "Ada sesuatu di atas meja yang tadi tidak ada di sana." });
            else GameUI.I.Say(new[] { "Lorong sudah sepi. Raka menyelinap keluar menuju ruang guru." }, () => GameUI.I.LoadScene("Area3_RuangGuru"));
        });
    }

    void OnPhoto() => GameUI.I.Photo(
        "[ foto dua anak ]\n\nRaka & Nara - 12 Agustus",
        "\"Jangan percaya suara bel setelah pukul 18.13...\"",
        () =>
        {
            if (Game.PhotoSeen) return;
            Game.PhotoSeen = true;
            GameUI.I.Say(new[] { "Raka menemukan foto dirinya bersama seorang anak perempuan bernama Nara.", "Ia merasa mengenalnya, tetapi tidak dapat mengingatnya." });
        });
}
