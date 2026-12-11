using UnityEngine;

// One falling piece of confetti: drifts sideways, spins, and is removed off screen.
public class ConfettiPiece : MonoBehaviour
{
    public float delay;
    float fall, sway, spin, phase;

    void Start()
    {
        fall = Random.Range(250f, 450f);
        sway = Random.Range(20f, 60f);
        spin = Random.Range(-360f, 360f);
        phase = Random.value * 10f;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        if (delay > 0f) { delay -= dt; return; }
        var rt = (RectTransform)transform;
        Vector2 p = rt.anchoredPosition;
        p.y -= fall * dt;
        p.x += Mathf.Sin(Time.unscaledTime * 3f + phase) * sway * dt;
        rt.anchoredPosition = p;
        rt.Rotate(0f, 0f, spin * dt);
        if (p.y < -1300f) Destroy(gameObject);
    }
}
