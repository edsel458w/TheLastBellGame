using System.Collections.Generic;
using UnityEngine;

// A spot Raka can press E on. Found by horizontal distance (the game is a single-lane side-scroller).
public class Interactable : MonoBehaviour
{
    public static readonly List<Interactable> All = new List<Interactable>();

    public string prompt = "[E] Periksa";
    public float radius = 2f;
    public System.Action onInteract;
    public System.Func<bool> enabledWhen;

    public bool Active => enabledWhen == null || enabledWhen();

    void OnEnable() => All.Add(this);
    void OnDisable() => All.Remove(this);
}
