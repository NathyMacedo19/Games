using UnityEngine;

// One background layer that follows the camera more slowly than the road (parallax)
// and repeats sideways forever. Factor 0 = moves with the world, 1 = fixed to the camera.
public class ParallaxLayer : MonoBehaviour
{
    [Range(0f, 1f)] public float factor = 0.5f;
    public float baseY = 0f;          // height of the layer, in world units
    public Transform cam;

    float width;                      // width of one copy of the sprite
    Transform[] copies;

    void Start()
    {
        if (cam == null && Camera.main != null) cam = Camera.main.transform;
        var sr = GetComponent<SpriteRenderer>();
        width = sr != null && sr.sprite != null ? sr.sprite.bounds.size.x * transform.localScale.x : 30f;

        // two extra copies, left and right, so the layer never shows an edge
        copies = new Transform[3];
        copies[1] = transform;
        for (int i = 0; i < 3; i += 2)
        {
            var c = new GameObject(name + " copy");
            c.transform.SetParent(transform.parent, false);
            var csr = c.AddComponent<SpriteRenderer>();
            csr.sprite = sr.sprite;
            csr.sortingOrder = sr.sortingOrder;
            csr.color = sr.color;
            c.transform.localScale = transform.localScale;
            copies[i] = c.transform;
        }
    }

    void LateUpdate()
    {
        if (cam == null || copies == null) return;
        float camX = cam.position.x;
        float x = camX * factor;
        // keep the middle copy under the camera
        float offset = Mathf.Repeat(camX - x + width / 2f, width) - width / 2f;
        float centre = camX - offset;
        for (int i = 0; i < 3; i++)
            copies[i].position = new Vector3(centre + (i - 1) * width, baseY, 0f);
    }
}
