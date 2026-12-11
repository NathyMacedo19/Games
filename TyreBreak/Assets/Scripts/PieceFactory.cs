using UnityEngine;

// Builds the two track pieces. Used by the planning phase at run time and by the editor test tool.
public static class PieceFactory
{
    // A 1.5 x 0.75 slope on the last tiles before the gap. Launches the car only on Slick (see Ramp).
    public static GameObject MakeRamp(Transform parent, int gapFrom, float top, Sprite art, Vector2 launch)
    {
        var go = new GameObject("Ramp " + gapFrom);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(gapFrom - 1.5f, top, 0f);
        var col = go.AddComponent<PolygonCollider2D>();
        col.points = new[] { new Vector2(0f, 0f), new Vector2(1.5f, 0f), new Vector2(1.5f, 0.75f) };
        go.AddComponent<Ramp>().launchVelocity = launch;
        if (art != null)
        {
            var a = new GameObject("Art");
            a.transform.SetParent(go.transform, false);
            a.transform.localPosition = new Vector3(0.75f, 0.375f, 0f);
            a.transform.localScale = new Vector3(1.5f, 0.75f, 1f);
            var sr = a.AddComponent<SpriteRenderer>();
            sr.sprite = art;
            sr.sortingOrder = 5;
        }
        return go;
    }

    // A plank across the whole gap, level with the road.
    public static GameObject MakeBridge(Transform parent, int gapFrom, int gapTo, float top, Sprite art)
    {
        float width = gapTo - gapFrom + 1;
        var go = new GameObject("Bridge " + gapFrom);
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(gapFrom + width / 2f, top - 0.15f, 0f);
        var col = go.AddComponent<BoxCollider2D>();
        col.size = new Vector2(width + 0.2f, 0.3f);
        if (art != null)
        {
            var a = new GameObject("Art");
            a.transform.SetParent(go.transform, false);
            a.transform.localScale = new Vector3(width, 0.3f, 1f);
            var sr = a.AddComponent<SpriteRenderer>();
            sr.sprite = art;
            sr.sortingOrder = 5;
        }
        return go;
    }
}
