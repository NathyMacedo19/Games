using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Planning phase: the car waits, the player looks along the track (A/D or arrow keys),
// clicks each slot to cycle Empty > Ramp > Bridge, then presses Start Race.
public class PlanningManager : MonoBehaviour
{
    [Header("Pieces available in this level")]
    public int rampsAvailable = 1;
    public int bridgesAvailable = 1;

    [Header("References")]
    public CarController car;
    public Camera cam;
    public Button startButton;
    public Image startButtonImage;
    public Sprite startLocked;
    public Sprite startReady;
    public Text hintText;              // planning instructions in the HUD
    public Sprite rampArt;
    public Sprite bridgeArt;
    public Vector2 rampLaunch = new Vector2(12f, 9f);
    public int bridgeMaxLength = 4;    // a bridge cannot span a wider gap: it falls short and the car drops

    [Header("Planning camera")]
    public float planningZoom = 12f;   // orthographic size while planning: shows more of the track
    public float panSpeed = 20f;
    public float minX = -8f;
    public float maxX = 291f;

    public bool IsPlanning { get; private set; } = true;

    PieceSlot[] slots;
    Rigidbody2D carBody;
    PixelPerfectCamera pixelPerfect;
    Transform camParent;
    Vector3 camLocalPos;
    float camSize;

    void Start()
    {
        slots = FindObjectsByType<PieceSlot>(FindObjectsSortMode.None).OrderBy(s => s.gapFrom).ToArray();
        foreach (PieceSlot s in slots) s.SetState(SlotState.Empty);

        carBody = car.GetComponent<Rigidbody2D>();
        carBody.simulated = false;
        car.enabled = false;

        // free the camera from the car and zoom out
        camParent = cam.transform.parent;
        camLocalPos = cam.transform.localPosition;
        camSize = cam.orthographicSize;
        pixelPerfect = cam.GetComponent<PixelPerfectCamera>();
        if (pixelPerfect != null) pixelPerfect.enabled = false;
        cam.transform.SetParent(null, true);
        cam.orthographicSize = planningZoom;

        if (startButton != null) startButton.gameObject.SetActive(true);
        Refresh();
    }

    void Update()
    {
        if (!IsPlanning) return;

        // pan along the track
        float dir = 0f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) dir += 1f;
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) dir -= 1f;
        Vector3 p = cam.transform.position;
        p.x = Mathf.Clamp(p.x + dir * panSpeed * Time.deltaTime, minX, maxX);
        cam.transform.position = p;

        // click a slot
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 screen = Mouse.current.position.ReadValue();
            if (IsOverStartButton(screen)) return; // the button handles its own click
            Vector2 world = cam.ScreenToWorldPoint(screen);
            PieceSlot slot = null;
            foreach (Collider2D hit in Physics2D.OverlapPointAll(world))
            {
                slot = hit.GetComponent<PieceSlot>();
                if (slot != null) break;
            }
            if (slot != null)
            {
                Cycle(slot);
                Debug.Log("Slot " + slot.gapFrom + ": " + slot.state);
            }
            else Debug.Log("Click at x " + world.x.ToString("0.0") + ", y " + world.y.ToString("0.0") + ": no slot here.");
        }
    }

    bool IsOverStartButton(Vector2 screen)
    {
        if (startButton == null || !startButton.gameObject.activeInHierarchy) return false;
        var rt = startButton.GetComponent<RectTransform>();
        Canvas canvas = startButton.GetComponentInParent<Canvas>();
        Camera uiCam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        return RectTransformUtility.RectangleContainsScreenPoint(rt, screen, uiCam);
    }

    // Empty > Ramp > Bridge > Empty, skipping a piece when none are left.
    void Cycle(PieceSlot slot)
    {
        SlotState next = slot.state;
        for (int i = 0; i < 3; i++)
        {
            next = next == SlotState.Empty ? SlotState.Ramp : next == SlotState.Ramp ? SlotState.Bridge : SlotState.Empty;
            if (next == SlotState.Empty || Left(next, slot) > 0) break;
        }
        slot.SetState(next);
        Refresh();
    }

    int Left(SlotState piece, PieceSlot ignore)
    {
        int used = slots.Count(s => s != ignore && s.state == piece);
        return (piece == SlotState.Ramp ? rampsAvailable : bridgesAvailable) - used;
    }

    bool AllFilled => slots.All(s => s.state != SlotState.Empty);

    void Refresh()
    {
        if (hintText != null)
        {
            int filled = slots.Count(s => s.state != SlotState.Empty);
            string goal = GameManager.Instance != null
                ? "\n3 STARS: finish with " + GameManager.Instance.starTimeLeft.ToString("0") + " s left and all " + GameManager.Instance.totalCaps + " valve caps"
                : "";
            hintText.text = AllFilled
                ? "READY! Press START RACE" + goal
                : "PLAN YOUR TRACK\nHold D / \u2192 to look ahead, A / \u2190 to go back. Click each slot to pick a ramp or a bridge.\n"
                  + "Slots filled: " + filled + "/" + slots.Length
                  + "   Ramps left: " + Left(SlotState.Ramp, null) + "   Bridges left: " + Left(SlotState.Bridge, null) + goal;
        }
        if (startButton == null) return;
        startButton.interactable = AllFilled;
        if (startButtonImage != null) startButtonImage.sprite = AllFilled ? startReady : startLocked;
    }

    // Hooked to the Start Race button.
    public void StartRace()
    {
        if (!IsPlanning) return;
        if (!AllFilled)
        {
            int filled = slots.Count(s => s.state != SlotState.Empty);
            Debug.Log("Fill every slot first: " + filled + " of " + slots.Length + " filled.");
            return;
        }
        IsPlanning = false;

        Transform pieces = new GameObject("Pieces").transform;
        foreach (PieceSlot s in slots)
        {
            if (s.state == SlotState.Ramp) PieceFactory.MakeRamp(pieces, s.gapFrom, s.top, rampArt, rampLaunch);
            else
            {
                int end = Mathf.Min(s.gapTo, s.gapFrom + bridgeMaxLength - 1);
                PieceFactory.MakeBridge(pieces, s.gapFrom, end, s.top, bridgeArt);
                if (end < s.gapTo) Debug.Log("Bridge too short for the gap at " + s.gapFrom + ": a ramp was needed.");
            }
            s.gameObject.SetActive(false);
        }

        // camera back on the car
        cam.transform.SetParent(camParent, false);
        cam.transform.localPosition = camLocalPos;
        cam.orthographicSize = camSize;
        if (pixelPerfect != null) pixelPerfect.enabled = true;

        if (startButton != null) startButton.gameObject.SetActive(false);
        if (hintText != null)
        {
            Transform box = hintText.transform.parent;   // the dark box behind the text
            (box != null && box.name == "PlanningHint" ? box.gameObject : hintText.gameObject).SetActive(false);
        }
        StartCoroutine(StartCarNextFrame());
    }

    // Wait one frame so the click on Start Race does not also swap the tyre.
    IEnumerator StartCarNextFrame()
    {
        yield return null;
        carBody.simulated = true;
        car.enabled = true;
        if (GameManager.Instance != null) GameManager.Instance.BeginRace(car);
    }
}
