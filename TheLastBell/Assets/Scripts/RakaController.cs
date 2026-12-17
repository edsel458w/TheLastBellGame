using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class RakaController : MonoBehaviour
{
    // Raka.controller "State" int values
    enum State { Idle, Walk, Run, Flashlight, Crouch, Shocked }

    [SerializeField] InputActionAsset actions;
    [SerializeField] Light2D flashlight; // spot light, child of Raka; aims along its local up
    [SerializeField] float walkSpeed = 2.5f, runSpeed = 5f, crouchSpeed = 1.2f, jumpSpeed = 6.5f;

    InputAction move, sprint, crouch, jump;
    Rigidbody2D rb;
    Animator anim;
    SpriteRenderer sr;
    bool flashlightOn;
    int stateHash;

    public bool Crouching { get; private set; } // Area 4: crouching behind the crate hides Raka
    public bool Frozen { get; set; } // set true on catch/cutscene; plays Shocked

    bool Locked => Frozen || GameUI.Busy; // no control during dialogs

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        stateHash = Animator.StringToHash("State");
        move = actions.FindAction("Player/Move", true);
        sprint = actions.FindAction("Player/Sprint", true);
        crouch = actions.FindAction("Player/Crouch", true);
        jump = actions.FindAction("Player/Jump", true);
    }

    void OnEnable() { move.Enable(); sprint.Enable(); crouch.Enable(); jump.Enable(); }
    void OnDisable() { move.Disable(); sprint.Disable(); crouch.Disable(); jump.Disable(); }

    public void Face(int dir) // sprites are drawn facing right
    {
        sr.flipX = dir < 0;
        var t = flashlight.transform;
        t.localPosition = new Vector3(Mathf.Abs(t.localPosition.x) * dir, t.localPosition.y, 0);
        t.localRotation = Quaternion.Euler(0, 0, dir < 0 ? 90 : -90);
    }

    void Update()
    {
        var k = Keyboard.current;
        // shortcut: flashlight key is hardcoded (no action in the input asset), move to an action when remapping is needed
        if (!Locked && k != null && k.fKey.wasPressedThisFrame) flashlightOn = !flashlightOn;
        flashlight.enabled = flashlightOn;

        if (!Locked && jump.WasPressedThisFrame() && Grounded())
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpSpeed);

        // nearest active Interactable within reach; E uses it
        Interactable target = null;
        if (!Locked)
            foreach (var it in Interactable.All)
            {
                float d = Mathf.Abs(it.transform.position.x - transform.position.x);
                if (it.Active && d < it.radius && (target == null || d < Mathf.Abs(target.transform.position.x - transform.position.x))) target = it;
            }
        GameUI.I.SetPrompt(target ? target.prompt : null);
        if (target && !GameUI.JustClosed && k != null && k.eKey.wasPressedThisFrame) target.onInteract?.Invoke();
    }

    bool Grounded()
    {
        foreach (var c in Physics2D.OverlapBoxAll(transform.position + Vector3.down * 0.05f, new Vector2(0.8f, 0.2f), 0))
            if (c.attachedRigidbody != rb && !c.isTrigger) return true;
        return false;
    }

    void FixedUpdate()
    {
        float x = Locked ? 0f : move.ReadValue<Vector2>().x;
        bool crouching = !Locked && crouch.IsPressed();
        Crouching = crouching;
        bool running = !crouching && sprint.IsPressed() && x != 0f;

        float speed = crouching ? crouchSpeed : running ? runSpeed : walkSpeed;
        rb.linearVelocity = new Vector2(x * speed, rb.linearVelocity.y);

        if (x != 0f) Face(x < 0f ? -1 : 1);

        State s = Frozen ? State.Shocked
                : crouching ? State.Crouch
                : running ? State.Run
                : x != 0f ? State.Walk
                : flashlightOn ? State.Flashlight
                : State.Idle;
        anim.SetInteger(stateHash, (int)s);
    }
}
