using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Area 1 per the storyline: the classroom door stays locked until Raka takes the key, then it leads to the Lorong.
public class StoryFlowTests : InputTestFixture
{
    Keyboard kb;

    public override void Setup()
    {
        base.Setup();
        kb = InputSystem.AddDevice<Keyboard>();
    }

    [UnityTest]
    public IEnumerator ClassroomDoorNeedsKey()
    {
        Game.IntroDone = true; // skip the SMS intro
        SceneManager.LoadScene("Area1_Kelas");
        yield return null; yield return null;

        Use("Pintu");
        yield return CloseDialogs();
        Assert.AreEqual("Area1_Kelas", SceneManager.GetActiveScene().name, "door opened without the key");
        Assert.IsFalse(Game.HasClassKey);

        Use("Kunci");
        yield return CloseDialogs();
        Assert.IsTrue(Game.HasClassKey, "key was not taken");

        Use("Pintu"); // with the key: one dialog line, then the fade to Area 2 (which also counts as Busy)
        for (float t = 0; t < 5 && SceneManager.GetActiveScene().name != "Area2_Lorong"; t += Time.unscaledDeltaTime)
        {
            Press(kb.eKey); yield return null;
            Release(kb.eKey); yield return null;
        }
        Assert.AreEqual("Area2_Lorong", SceneManager.GetActiveScene().name, "door did not lead to the Lorong");
    }

    // Area 3 per the storyline: the gudang key must be taken in the Ruang Guru before Raka can leave toward the Gudang.
    [UnityTest]
    public IEnumerator RuangGuruNeedsGudangKey()
    {
        SceneManager.LoadScene("Area3_RuangGuru");
        yield return null; yield return null;
        yield return CloseDialogs(); // entry narration

        Use("Pintu");
        yield return CloseDialogs();
        Assert.IsFalse(Game.HasGudangKey);
        Assert.AreEqual("Area3_RuangGuru", SceneManager.GetActiveScene().name, "left without the key");

        Use("Kunci");
        yield return CloseDialogs();
        Assert.IsTrue(Game.HasGudangKey, "gudang key was not taken");
        Assert.IsNull(GameObject.Find("KunciGudang"), "key sprite still on the desk");

        Use("Kaset"); // Adegan 4: Raka menemukan kaset
        yield return CloseDialogs();
        Assert.IsTrue(Game.HasCassette, "cassette was not taken");
    }

    // Adegan 3 per the storyline table: after escaping the Lorong, Raka finds the old photo on a classroom desk, then moves on to the Ruang Guru.
    [UnityTest]
    public IEnumerator PhotoInClassroomAfterChase()
    {
        Game.IntroDone = Game.HasClassKey = Game.EscapedChase1 = true;
        SceneManager.LoadScene("Area1_Kelas");
        yield return null; yield return null;
        yield return CloseDialogs(); // "napas Raka tersengal"

        Use("Pintu");
        yield return CloseDialogs();
        Assert.AreEqual("Area1_Kelas", SceneManager.GetActiveScene().name, "left before seeing the photo");

        Use("Foto");
        yield return CloseDialogs(); // E closes the photo, then the narration
        Assert.IsTrue(Game.PhotoSeen);

        Use("Pintu");
        for (float t = 0; t < 5 && SceneManager.GetActiveScene().name != "Area3_RuangGuru"; t += Time.unscaledDeltaTime)
        {
            Press(kb.eKey); yield return null;
            Release(kb.eKey); yield return null;
        }
        Assert.AreEqual("Area3_RuangGuru", SceneManager.GetActiveScene().name);
    }

    // Adegan 4 (Gudang): playing the cassette starts Chase 2; crouching behind the crate lets the shadow pass by.
    [UnityTest]
    public IEnumerator GudangHideBehindCrate() { yield return GudangChase(hide: true); }

    [UnityTest]
    public IEnumerator GudangCaughtWithoutHiding() { yield return GudangChase(hide: false); }

    IEnumerator GudangChase(bool hide)
    {
        SceneManager.LoadScene("Area4_Gudang");
        yield return null; yield return null;
        yield return CloseDialogs(); // "Raka membuka gembok..."

        var raka = Object.FindAnyObjectByType<RakaController>();
        raka.transform.position = new Vector3(Object.FindObjectsByType<Interactable>().First(i => i.name == "Peti").transform.position.x, raka.transform.position.y, 0);
        Use("Tape");
        yield return CloseDialogs(); // cassette lines, then the shadow behind the door
        if (hide) Press(kb.cKey);

        for (float t = 0; t < 15 && !raka.Frozen && GameObject.Find("Shadow").GetComponent<SpriteRenderer>().enabled; t += Time.deltaTime) yield return null;
        if (hide) Release(kb.cKey);

        Assert.AreEqual(!hide, raka.Frozen, hide ? "caught while hiding" : "not caught in the open");
        if (hide) Assert.IsFalse(GameObject.Find("Shadow").GetComponent<SpriteRenderer>().enabled, "shadow never left");
    }

    // Adegan 5-7: the last clue starts the final chase; at the storage-room door the flashback plays, the shadow turns back
    // into Nara, and opening the door ends the game on "Kali ini, pintunya sudah terbuka."
    [UnityTest]
    public IEnumerator LorongTerbakarEnding()
    {
        SceneManager.LoadScene("Area5_LorongTerbakar");
        yield return null; yield return null;
        yield return CloseDialogs();

        Use("Pintu"); // nothing remembered yet: the door does not end the game
        yield return CloseDialogs();
        Assert.IsNull(GameObject.Find("End"), "ended before the clue");

        Use("Kertas");
        yield return CloseDialogs(); // clue, memory, the shadow returns -> chase starts
        var raka = Object.FindAnyObjectByType<RakaController>();
        var door = Object.FindObjectsByType<Interactable>().First(i => i.name == "Pintu").transform.position.x;
        raka.transform.position = new Vector3(door - 1f, raka.transform.position.y, 0); // reached the last door

        var shadow = GameObject.Find("Shadow").GetComponent<SpriteRenderer>();
        for (float t = 0; t < 20 && !(shadow.sprite.name == "nara_spritesheet_0" && !GameUI.Busy && !raka.Frozen); t += Time.deltaTime)
        {
            if (GameUI.Busy) { Press(kb.eKey); yield return null; Release(kb.eKey); }
            yield return null;
        }
        Assert.AreEqual("nara_spritesheet_0", shadow.sprite.name, "the shadow did not turn back into Nara");

        Use("Pintu");
        GameObject end = null;
        for (float t = 0; t < 20 && end == null; t += Time.deltaTime)
        {
            if (GameUI.Busy) { Press(kb.eKey); yield return null; Release(kb.eKey); }
            yield return null;
            end = GameObject.Find("End");
        }
        Assert.IsNotNull(end, "ending screen never appeared");
        Assert.AreEqual("Kali ini, pintunya sudah terbuka.", end.GetComponent<UnityEngine.UI.Text>().text);
    }

    // Main menu: [ MULAI PERMAINAN ] starts a fresh game in the classroom, even after a previous run.
    [UnityTest]
    public IEnumerator MenuStartsNewGame()
    {
        Game.HasClassKey = Game.PhotoSeen = true; // left over from an earlier playthrough
        SceneManager.LoadScene("MainMenu");
        yield return null; yield return null;

        GameObject.Find("Mulai").GetComponent<UnityEngine.UI.Button>().onClick.Invoke();
        for (float t = 0; t < 5 && SceneManager.GetActiveScene().name != "Area1_Kelas"; t += Time.unscaledDeltaTime) yield return null;
        Assert.AreEqual("Area1_Kelas", SceneManager.GetActiveScene().name);
        Assert.IsFalse(Game.HasClassKey || Game.PhotoSeen, "story flags were not reset");
    }

    static void Use(string name) =>
        Object.FindObjectsByType<Interactable>().First(i => i.name == name).onInteract();

    IEnumerator CloseDialogs()
    {
        for (int n = 0; n < 40 && GameUI.Busy; n++)
        {
            Press(kb.eKey); yield return null;
            Release(kb.eKey); yield return null;
        }
        Assert.IsFalse(GameUI.Busy, "dialog never closed");
        yield return null;
    }
}
