using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public enum TyreType { Slick, Offroad, Wet }

public class CarController : MonoBehaviour
{
    public float fallLimitY = -10f;

    [Header("Speed")]
    public float rightTyreSpeed = 3f;
    public float wrongTyreSpeed = 1.5f;

    [Header("Tyres")]
    public TyreType currentTyre = TyreType.Slick;
    public float swapTime = 0.3f;
    public Sprite slickSprite;
    public Sprite offroadSprite;
    public Sprite wetSprite;

    public SurfaceType currentSurface = SurfaceType.Asphalt;
    public bool OnRightTyre => IsRightTyre(currentTyre, currentSurface);

    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private float swapTimer = 0f;
    private GripMeter grip;
    private bool wasPaused = false;
    private bool airborne = false;   // true after a ramp launch, until the car lands

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        grip = GetComponent<GripMeter>();
        UpdateSprite();
    }

    void Update()
    {
        if (swapTimer > 0f)
            swapTimer -= Time.deltaTime;

        bool justResumed = wasPaused;
        wasPaused = Time.timeScale == 0f;
        if (wasPaused || justResumed) return; // paused, or the click that pressed Resume

        bool key = Keyboard.current.spaceKey.wasPressedThisFrame;
        bool click = Mouse.current.leftButton.wasPressedThisFrame && !ClickIsOnAButton();

        if ((key || click) && swapTimer <= 0f)
        {
            SwapTyre();
            Debug.Log("Tyre swap by " + (key ? "Space" : "mouse click") + " at x=" + transform.position.x.ToString("0") + " -> " + currentTyre);
        }
    }

    void FixedUpdate()
    {
        if (transform.position.y < fallLimitY)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
            if (GameManager.Instance != null) GameManager.Instance.Lose("Fell into a gap");
            return;
        }

        if (grip.IsEmpty)
        {
            rb.linearVelocity = Vector2.zero;
            if (GameManager.Instance != null) GameManager.Instance.Lose("Grip lost: wrong tyre for too long");
            return;
        }

        if (airborne) return; // keep the launch speed while in the air

        float speed = OnRightTyre ? rightTyreSpeed : wrongTyreSpeed;
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }

    // Called by a Ramp when the car hits it on the Slick tyre.
    public void Launch(Vector2 velocity)
    {
        airborne = true;
        rb.linearVelocity = velocity;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!airborne) return;
        // land when touching something from above (a floor, not a wall)
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f && collision.collider.GetComponent<Ramp>() == null)
            {
                airborne = false;
                return;
            }
        }
    }

    // A click on a UI button (Resume, Retry...) must not also swap the tyre.
    static bool ClickIsOnAButton()
    {
        if (EventSystem.current == null) return false;
        var data = new PointerEventData(EventSystem.current) { position = Mouse.current.position.ReadValue() };
        var hits = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(data, hits);
        foreach (RaycastResult h in hits)
            if (h.gameObject.GetComponentInParent<UnityEngine.UI.Selectable>() != null) return true;
        return false;
    }

    void SwapTyre()
    {
        // Slick -> Offroad -> Wet -> Slick
        currentTyre = (TyreType)(((int)currentTyre + 1) % 3);
        SoundFX.Play("swap", 0.6f);
        swapTimer = swapTime;
        UpdateSprite();
        if (GameManager.Instance != null) GameManager.Instance.Swaps++;
    }

    void UpdateSprite()
    {
        if (currentTyre == TyreType.Slick) sr.sprite = slickSprite;
        else if (currentTyre == TyreType.Offroad) sr.sprite = offroadSprite;
        else sr.sprite = wetSprite;
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        Surface surface = collision.gameObject.GetComponent<Surface>();
        if (surface != null && surface.type != currentSurface)
        {
            currentSurface = surface.type;
            Debug.Log("Surface now " + currentSurface + " at x=" + transform.position.x.ToString("0"));
        }
    }

    bool IsRightTyre(TyreType tyre, SurfaceType surface)
    {
        if (surface == SurfaceType.Asphalt) return tyre == TyreType.Slick;
        if (surface == SurfaceType.Mud) return tyre == TyreType.Offroad;
        return tyre == TyreType.Wet;
    }
}