using UnityEngine;
using UnityEngine.SceneManagement;

// Rain sound: loops Assets/Resources/SFX/rain while the camera is over a wet stretch
// (the "Rain ..." objects made by Tyre Break > Add Rain), fading in and out.
// Created automatically in every scene, no set-up needed.
public class RainSound : MonoBehaviour
{
    public float maxVolume = 0.5f;
    public float fadeSpeed = 1.5f;   // volume per second

    AudioSource source;
    Vector2[] zones;                 // x from, x to
    Transform cam;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        SceneManager.sceneLoaded += (s, m) => Create();
        Create();
    }

    static void Create()
    {
        if (FindFirstObjectByType<RainSound>() != null) return;
        if (GameObject.Find("Rain") == null) return;   // levels without rain
        new GameObject("RainSound").AddComponent<RainSound>();
    }

    void Start()
    {
        var clip = Resources.Load<AudioClip>("SFX/rain");
        if (clip == null) { enabled = false; return; }
        source = gameObject.AddComponent<AudioSource>();
        source.clip = clip;
        source.loop = true;
        source.volume = 0f;
        source.Play();
        if (Camera.main != null) cam = Camera.main.transform;

        var root = GameObject.Find("Rain");
        var list = new System.Collections.Generic.List<Vector2>();
        foreach (ParticleSystem ps in root.GetComponentsInChildren<ParticleSystem>())
        {
            float half = ps.shape.scale.x / 2f;
            float x = ps.transform.position.x;
            list.Add(new Vector2(x - half, x + half));
        }
        zones = list.ToArray();
    }

    void Update()
    {
        if (cam == null || zones == null) return;
        float x = cam.position.x;
        bool inRain = false;
        foreach (Vector2 z in zones)
            if (x > z.x - 3f && x < z.y + 3f) { inRain = true; break; }
        bool raceOver = GameManager.Instance != null &&
                        (GameManager.Instance.State == RaceState.Won || GameManager.Instance.State == RaceState.Lost);
        float target = inRain && !raceOver ? maxVolume : 0f;
        source.volume = Mathf.MoveTowards(source.volume, target, fadeSpeed * Time.unscaledDeltaTime);
    }
}
