using UnityEngine;
using UnityEngine.UI;

// Confetti when the level is won. The pieces are UI images on top of the
// canvas, so they fall in front of the FINISH panel too.
public class Confetti : MonoBehaviour
{
    public int pieces = 160;
    bool played;

    static readonly Color[] colours =
    {
        new Color(0.91f, 0.76f, 0.25f), new Color(0.9f, 0.3f, 0.3f),
        new Color(0.3f, 0.6f, 0.95f), new Color(0.4f, 0.8f, 0.4f), Color.white
    };

    void Update()
    {
        if (played || GameManager.Instance == null) return;
        if (GameManager.Instance.State != RaceState.Won) return;
        played = true;

        var canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;
        var layer = new GameObject("ConfettiLayer", typeof(RectTransform));
        var lrt = (RectTransform)layer.transform;
        lrt.SetParent(canvas.transform, false);
        lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
        lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
        layer.transform.SetAsLastSibling();

        for (int i = 0; i < pieces; i++)
        {
            var go = new GameObject("Piece", typeof(RectTransform), typeof(Image));
            var rt = (RectTransform)go.transform;
            rt.SetParent(lrt, false);
            rt.anchorMin = rt.anchorMax = new Vector2(Random.value, 1f);
            rt.sizeDelta = new Vector2(Random.Range(10f, 18f), Random.Range(16f, 28f));
            var img = go.GetComponent<Image>();
            img.color = colours[Random.Range(0, colours.Length)];
            img.raycastTarget = false;
            var p = go.AddComponent<ConfettiPiece>();
            p.delay = Random.Range(0f, 1.2f);
            rt.anchoredPosition = new Vector2(0f, Random.Range(20f, 200f));
        }
    }
}
