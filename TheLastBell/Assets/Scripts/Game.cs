using UnityEngine;

// Story progress that must survive scene loads.
public static class Game
{
    public static bool IntroDone, HasClassKey, EscapedChase1, PhotoSeen, HasGudangKey, HasCassette;

    // This project disables domain reload on Play, so statics must be reset by hand.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        NewGame();
        Interactable.All.Clear();
    }

    public static void NewGame() => IntroDone = HasClassKey = EscapedChase1 = PhotoSeen = HasGudangKey = HasCassette = false;

    // Art is 544x304 px at 16 PPU, so a pixel position in the area PNG maps to a world point.
    public static Vector3 P(SpriteRenderer area, float px, float py) =>
        area.bounds.center + new Vector3((px - 272f) / 16f, (152f - py) / 16f, 0f);

    // A prop from properti_the_last_bell (160x112 cells, centre pivot, prop drawn on the cell's bottom edge) standing at a pixel point of the area.
    public static SpriteRenderer Prop(string name, Sprite sprite, SpriteRenderer area, float px, float pyBottom)
    {
        var sr = new GameObject(name).AddComponent<SpriteRenderer>();
        sr.sprite = sprite; sr.sortingOrder = 1;
        sr.transform.position = P(area, px, pyBottom) + new Vector3(0, 56f / 16f, 0);
        return sr;
    }

    public static Interactable Make(string name, Vector3 pos, float radius, string prompt, System.Action act, System.Func<bool> enabledWhen = null)
    {
        var it = new GameObject(name).AddComponent<Interactable>();
        it.transform.position = pos;
        it.radius = radius; it.prompt = prompt; it.onInteract = act; it.enabledWhen = enabledWhen;
        return it;
    }
}
