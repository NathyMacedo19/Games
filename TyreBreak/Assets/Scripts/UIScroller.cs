using UnityEngine;
using UnityEngine.UI;

// each 'width' wide; when one leaves the screen it jumps to the right end.
public class UIScroller : MonoBehaviour
{
    public float speed = 50f;   // pixels per second
    public float width = 1920f; // width of one copy

    void Update()
    {
        var rt = (RectTransform)transform;
        Vector2 p = rt.anchoredPosition;
        p.x -= speed * Time.unscaledDeltaTime;
        if (p.x <= -width) p.x += width;
        rt.anchoredPosition = p;
    }
}
