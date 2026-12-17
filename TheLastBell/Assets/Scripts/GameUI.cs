using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Overlay UI built at runtime: typewriter dialog, [E] prompt, photo viewer, fade and the TERTANGKAP screen.
public class GameUI : MonoBehaviour
{
    static GameUI i;
    public static GameUI I => i ? i : (i = new GameObject("GameUI").AddComponent<GameUI>());
    public static bool Busy => i && i.busy;
    public static bool JustClosed => i && i.closedFrame == Time.frameCount; // lets the E that closed a dialog not re-trigger an interaction

    const float CharDelay = 0.022f; // 22 ms per character (UI spec)

    bool busy, retrying;
    int closedFrame = -1;
    Font font;
    Image fade, dialogBox, photoDim, gameOverBox;
    Text prompt, dialogText, photoText, endText;

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay; canvas.sortingOrder = 100;
        var cs = gameObject.AddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; cs.referenceResolution = new Vector2(1280, 720);
        gameObject.AddComponent<GraphicRaycaster>();
        // child of this DontDestroyOnLoad object, so mouse clicks on UI still work after a scene change
        if (!FindAnyObjectByType<EventSystem>()) new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule)).transform.SetParent(transform);

        fade = Img("Fade", transform, new Color(0, 0, 0, 0), 0, 0, 1, 1); fade.raycastTarget = false;
        endText = Txt("End", transform, 40, TextAnchor.MiddleCenter, Color.white, 0.1f, 0.4f, 0.9f, 0.6f, 0); // above the fade
        prompt = Txt("Prompt", transform, 28, TextAnchor.MiddleCenter, Color.white, 0.3f, 0.27f, 0.7f, 0.33f, 0);

        dialogBox = Img("Dialog", transform, new Color(0, 0, 0, 0.85f), 0.1f, 0.03f, 0.9f, 0.25f); dialogBox.raycastTarget = false;
        dialogText = Txt("Text", dialogBox.transform, 26, TextAnchor.UpperLeft, Color.white, 0, 0, 1, 1, 18);

        photoDim = Img("Photo", transform, new Color(0, 0, 0, 0.65f), 0, 0, 1, 1);
        var card = Img("Card", photoDim.transform, new Color(0.93f, 0.9f, 0.8f), 0.3f, 0.25f, 0.7f, 0.8f);
        photoText = Txt("Text", card.transform, 30, TextAnchor.MiddleCenter, new Color(0.1f, 0.08f, 0.06f), 0, 0, 1, 1, 24);
        Txt("Hint", photoDim.transform, 22, TextAnchor.MiddleCenter, Color.white, 0.2f, 0.1f, 0.8f, 0.18f, 0).text = "[Klik] Balik foto     [E / ESC] Tutup";

        // TERTANGKAP screen from tertangkap.aseprite: "getar" (6 x 60 ms) once, then "idle" (8 x 150 ms) looping
        gameOverBox = Img("GameOver", transform, Color.black, 0, 0, 1, 1);
        var stage = Stage(gameOverBox.transform);
        var anim = Px(stage, "Anim", null, 0, 0, 544, 304).gameObject.AddComponent<SpriteAnim>();
        anim.frames = LoadFrames("UI/Tertangkap");
        anim.seconds = anim.frames.Select((_, n) => n < 6 ? 0.06f : 0.15f).ToArray();
        anim.loopFrom = 6;
        HitButton(stage, "Retry", 147, 183, 250, 24, Retry);  // button rects of the idle frames
        HitButton(stage, "ToMenu", 147, 216, 250, 24, ToMenu);

        HideAll();
    }

    // ---- public API -------------------------------------------------------------------------

    public void BeginScene() // call from each area's director
    {
        StopAllCoroutines();
        busy = retrying = false;
        var cam = Camera.main;
        cam.orthographicSize = Mathf.Max(9.5f, 17f / cam.aspect); // whole room on any aspect: 19 units tall, 34 wide
        HideAll();
        SetAlpha(1);
        StartCoroutine(FadeTo(0, 0.6f));
    }

    public void SetPrompt(string s)
    {
        bool on = s != null && !busy;
        prompt.gameObject.SetActive(on);
        if (on) prompt.text = s;
    }

    public void Say(string[] lines, Action done = null) => StartCoroutine(SayCo(lines, done));
    public void Photo(string front, string back, Action done = null) => StartCoroutine(PhotoCo(front, back, done));
    public void LoadScene(string name) => StartCoroutine(LoadCo(name));
    public void GameOver() => StartCoroutine(GameOverCo());
    public Coroutine Fade(float alpha, float seconds) => StartCoroutine(FadeTo(alpha, seconds));
    public void End(string text) => StartCoroutine(EndCo(text));

    // ---- coroutines -------------------------------------------------------------------------

    IEnumerator SayCo(string[] lines, Action done)
    {
        busy = true; prompt.gameObject.SetActive(false); dialogBox.gameObject.SetActive(true);
        foreach (var line in lines)
        {
            dialogText.text = "";
            yield return null; // the key press that opened this dialog must not skip it
            for (int c = 1; c <= line.Length && !Next(); c++)
            {
                dialogText.text = line.Substring(0, c);
                yield return new WaitForSeconds(CharDelay);
            }
            dialogText.text = line;
            yield return null;
            while (!Next()) yield return null;
        }
        dialogBox.gameObject.SetActive(false);
        Close();
        done?.Invoke();
    }

    IEnumerator PhotoCo(string front, string back, Action done)
    {
        busy = true; prompt.gameObject.SetActive(false); photoDim.gameObject.SetActive(true);
        bool flipped = false; photoText.text = front;
        yield return null;
        while (true)
        {
            if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame) { flipped = !flipped; photoText.text = flipped ? back : front; }
            var k = Keyboard.current;
            if (k != null && (k.eKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame)) break;
            yield return null;
        }
        photoDim.gameObject.SetActive(false);
        Close();
        done?.Invoke();
    }

    IEnumerator LoadCo(string name)
    {
        busy = true; prompt.gameObject.SetActive(false);
        yield return FadeTo(1, 0.5f);
        SceneManager.LoadScene(name);
    }

    IEnumerator EndCo(string text) // final black screen; the game stays here
    {
        busy = true; prompt.gameObject.SetActive(false);
        yield return FadeTo(1, 1.5f);
        endText.text = text; endText.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        endText.text = text + "\n\n\n<size=22>[E] Kembali ke menu utama</size>";
        while (!Next()) yield return null;
        ToMenu();
    }

    IEnumerator GameOverCo()
    {
        busy = true; prompt.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.4f); // let the attack frame show
        gameOverBox.gameObject.SetActive(true);
        while (true)
        {
            var k = Keyboard.current;
            if (k != null && (k.enterKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame)) { Retry(); yield break; }
            yield return null;
        }
    }

    IEnumerator FadeTo(float a, float t)
    {
        float s = fade.color.a;
        for (float e = 0; e < t; e += Time.deltaTime) { SetAlpha(Mathf.Lerp(s, a, e / t)); yield return null; }
        SetAlpha(a);
    }

    // ---- helpers ----------------------------------------------------------------------------

    // ---- 544x304 art screens (Aseprite canvases) -----------------------------------------------

    public static Sprite[] LoadFrames(string path) => Resources.LoadAll<Sprite>(path).OrderBy(s => s.name).ToArray();

    public static RectTransform Stage(Transform parent) // fits a 544x304 canvas into the screen, letterboxed
    {
        var g = new GameObject("Stage", typeof(RectTransform), typeof(AspectRatioFitter));
        g.transform.SetParent(parent, false);
        var r = (RectTransform)g.transform;
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
        var f = g.GetComponent<AspectRatioFitter>();
        f.aspectMode = AspectRatioFitter.AspectMode.FitInParent; f.aspectRatio = 544f / 304f;
        return r;
    }

    public static Image Px(Transform stage, string name, Sprite sprite, float x, float y, float w, float h) // x,y: top-left pixel
    {
        var im = new GameObject(name, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        im.transform.SetParent(stage, false);
        var r = im.rectTransform;
        r.anchorMin = new Vector2(x / 544f, 1 - (y + h) / 304f); r.anchorMax = new Vector2((x + w) / 544f, 1 - y / 304f);
        r.offsetMin = r.offsetMax = Vector2.zero;
        im.sprite = sprite;
        return im;
    }

    static void HitButton(Transform stage, string name, float x, float y, float w, float h, UnityEngine.Events.UnityAction onClick)
    {
        var img = Px(stage, name, null, x, y, w, h);
        var b = img.gameObject.AddComponent<Button>(); // the button art is in the frames; this only lights it on hover
        b.targetGraphic = img;
        var c = b.colors;
        c.normalColor = c.selectedColor = new Color(1, 1, 1, 0); c.highlightedColor = new Color(1, 1, 1, 0.18f); c.pressedColor = new Color(1, 1, 1, 0.3f);
        b.colors = c;
        b.onClick.AddListener(onClick);
    }

    void ToMenu()
    {
        if (retrying) return;
        retrying = true;
        StopAllCoroutines();
        LoadScene("MainMenu");
    }

    void Retry() // checkpoint = start of the current area
    {
        if (retrying) return;
        retrying = true;
        StopAllCoroutines();
        LoadScene(SceneManager.GetActiveScene().name);
    }

    void Close() { busy = false; closedFrame = Time.frameCount; }

    static bool Next()
    {
        var k = Keyboard.current;
        return (k != null && (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame))
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);
    }

    void SetAlpha(float a) { var c = fade.color; c.a = a; fade.color = c; }

    void HideAll()
    {
        prompt.gameObject.SetActive(false); dialogBox.gameObject.SetActive(false); endText.gameObject.SetActive(false);
        photoDim.gameObject.SetActive(false); gameOverBox.gameObject.SetActive(false);
    }

    Image Img(string name, Transform parent, Color c, float x0, float y0, float x1, float y1)
    {
        var g = new GameObject(name, typeof(RectTransform), typeof(Image));
        g.transform.SetParent(parent, false);
        var r = (RectTransform)g.transform;
        r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1); r.offsetMin = r.offsetMax = Vector2.zero;
        var im = g.GetComponent<Image>(); im.color = c;
        return im;
    }

    Text Txt(string name, Transform parent, int size, TextAnchor anchor, Color c, float x0, float y0, float x1, float y1, float pad)
    {
        var g = new GameObject(name, typeof(RectTransform), typeof(Text));
        g.transform.SetParent(parent, false);
        var r = (RectTransform)g.transform;
        r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1);
        r.offsetMin = new Vector2(pad, pad); r.offsetMax = new Vector2(-pad, -pad);
        var t = g.GetComponent<Text>();
        t.font = font; t.fontSize = size; t.alignment = anchor; t.color = c; t.raycastTarget = false;
        return t;
    }
}
