using UnityEngine;

// Plays short sound effects. Put the files in Assets/Resources/SFX with these names:
// swap, cap, nails, jump, win, lose  (mp3, ogg or wav). A missing file is simply silent.
public static class SoundFX
{
    static AudioSource source;

    public static void Play(string name, float volume = 0.8f)
    {
        AudioClip clip = Resources.Load<AudioClip>("SFX/" + name);
        if (clip == null) return;
        if (source == null)
        {
            var go = new GameObject("SoundFX");
            Object.DontDestroyOnLoad(go);
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
        }
        source.PlayOneShot(clip, volume);
    }
}
