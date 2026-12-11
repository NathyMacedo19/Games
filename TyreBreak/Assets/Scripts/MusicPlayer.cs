using UnityEngine;

// Plays background music in a loop and keeps playing between scenes.
// Each scene can have its own track: when a new scene has a different clip,
// the music changes; if it is the same clip, it carries on without restarting.
[RequireComponent(typeof(AudioSource))]
public class MusicPlayer : MonoBehaviour
{
    static MusicPlayer instance;
    [Range(0f, 1f)] public float volume = 0.4f;

    void Awake()
    {
        var source = GetComponent<AudioSource>();
        if (instance != null)
        {
            instance.Switch(source.clip);
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;
        if (source.clip != null) source.Play();
    }

    void Switch(AudioClip clip)
    {
        var source = GetComponent<AudioSource>();
        if (clip == null) return;
        if (clip == source.clip) { if (!source.isPlaying) source.Play(); return; } // e.g. after Retry
        source.clip = clip;
        source.Play();
    }

    // Stops the music (at the end of a race, so the win/lose sound is heard alone).
    public static void StopMusic()
    {
        if (instance != null) instance.GetComponent<AudioSource>().Stop();
    }
}
