using UnityEngine;
using UnityEngine.UI;

// The car on the menu road: bounces a little and changes tyre every few seconds.
public class MenuCar : MonoBehaviour
{
    public Sprite[] tyres;
    public float swapEvery = 1.6f;

    Image image;
    Vector2 basePos;
    int index;
    float timer;

    void Start()
    {
        image = GetComponent<Image>();
        basePos = ((RectTransform)transform).anchoredPosition;
    }

    void Update()
    {
        var rt = (RectTransform)transform;
        rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Abs(Mathf.Sin(Time.unscaledTime * 9f)) * 4f);

        if (tyres == null || tyres.Length == 0 || image == null) return;
        timer += Time.unscaledDeltaTime;
        if (timer >= swapEvery)
        {
            timer = 0f;
            index = (index + 1) % tyres.Length;
            image.sprite = tyres[index];
        }
    }
}
