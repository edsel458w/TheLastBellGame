using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Menu utama from menu_lorong_544x304.aseprite (animated corridor, lamps, embers, logo) and
// menu_tombol_states_544.aseprite (normal / hover / pressed for each button).
public class MenuUtama : MonoBehaviour
{
    Font font;
    GameObject panel;
    Text panelText;

    void Start()
    {
        GameUI.I.BeginScene(); // fade in + EventSystem
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        var canvas = new GameObject("MenuCanvas").AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 50; // under GameUI's fade (100)
        var cs = canvas.gameObject.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1280, 720); cs.matchWidthOrHeight = 0.5f;
        canvas.gameObject.AddComponent<GraphicRaycaster>();

        var black = new GameObject("Black", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        black.transform.SetParent(canvas.transform, false);
        black.rectTransform.anchorMin = Vector2.zero; black.rectTransform.anchorMax = Vector2.one; black.color = Color.black;
        var stage = GameUI.Stage(canvas.transform);

        // Logo, buttons and the back window are only placed right on frame 0 of the .aseprite, so they are static layers here
        var bg = GameUI.Px(stage, "Lorong", null, 0, 0, 544, 304).gameObject.AddComponent<SpriteAnim>();
        bg.frames = GameUI.LoadFrames("UI/MenuBG");
        bg.seconds = new float[bg.frames.Length];
        for (int n = 0; n < bg.seconds.Length; n++) bg.seconds[n] = 0.1f;
        GameUI.Px(stage, "LogoJendela", Resources.Load<Sprite>("UI/menu_static"), 0, 0, 544, 304).raycastTarget = false;

        var start = MakeButton(stage, "Mulai", "Btn_Mulai", 176, 152, 192, () => { Game.NewGame(); GameUI.I.LoadScene("Area1_Kelas"); });
        MakeButton(stage, "Kontrol", "Btn_Kontrol", 158, 190, 228, () => Show(
            "KONTROL / CARA MAIN\n\n" +
            "A / D  - jalan          Shift - lari\n" +
            "C  - jongkok / sembunyi     Space - lompat\n" +
            "F  - senter          E - periksa / lanjut dialog\n\n" +
            "Hindari sosok hitam. Kumpulkan petunjuk: foto, kunci, kaset."));
        MakeButton(stage, "Kredit", "Btn_Kredit", 216, 228, 112, () => Show(
            "KREDIT\n\nKelompok 6 - IFB-303 Teknik Multimedia\nInstitut Teknologi Nasional\n\n" +
            "Alfarezal Fathir Rivansyah\nHandhika Adhitya Pranata\nMohammad Imam Tanthowi\nEdsel Sulthan"));
        MakeButton(stage, "Keluar", "Btn_Keluar", 216, 262, 112, Application.Quit);

        panel = GameUI.Px(stage, "Panel", null, 92, 60, 360, 200).gameObject;
        panel.GetComponent<Image>().color = new Color(0.03f, 0.04f, 0.08f, 1f);
        panelText = Label(panel.transform, 24, Color.white, 0.05f, 0.15f, 0.95f, 0.95f);
        Label(panel.transform, 18, new Color(0.7f, 0.7f, 0.75f), 0f, 0f, 1f, 0.12f).text = "[ESC / E] Kembali";
        panel.SetActive(false);

        EventSystem.current?.SetSelectedGameObject(start.gameObject); // keyboard: arrows + Enter
    }

    void Update()
    {
        var k = Keyboard.current;
        if (panel.activeSelf && k != null && (k.escapeKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame)) panel.SetActive(false);
    }

    void Show(string text) { panelText.text = text; panel.SetActive(true); }

    static Button MakeButton(Transform stage, string name, string art, float x, float y, float w, UnityEngine.Events.UnityAction onClick)
    {
        var img = GameUI.Px(stage, name, Resources.Load<Sprite>($"UI/MenuButtons/{art}_normal"), x, y, w, 24);
        var b = img.gameObject.AddComponent<Button>();
        b.targetGraphic = img;
        b.transition = Selectable.Transition.SpriteSwap;
        var hover = Resources.Load<Sprite>($"UI/MenuButtons/{art}_hover");
        b.spriteState = new SpriteState
        {
            highlightedSprite = hover, selectedSprite = hover,
            pressedSprite = Resources.Load<Sprite>($"UI/MenuButtons/{art}_pressed"),
        };
        b.onClick.AddListener(onClick);
        return b;
    }

    Text Label(Transform parent, int size, Color color, float x0, float y0, float x1, float y1)
    {
        var t = new GameObject("Text", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        t.transform.SetParent(parent, false);
        t.rectTransform.anchorMin = new Vector2(x0, y0); t.rectTransform.anchorMax = new Vector2(x1, y1);
        t.rectTransform.offsetMin = t.rectTransform.offsetMax = Vector2.zero;
        t.font = font; t.fontSize = size; t.color = color; t.alignment = TextAnchor.MiddleCenter; t.raycastTarget = false;
        return t;
    }
}
