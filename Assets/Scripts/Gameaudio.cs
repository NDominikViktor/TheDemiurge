using UnityEngine;

public class GameAudio : MonoBehaviour
{
    public static GameAudio Instance;

    [Header("Clips")]
    public AudioClip pickup;
    public AudioClip drop;
    public AudioClip doorOpen;
    public AudioClip npcTalk;
    public AudioClip ambient;
    public AudioClip glitch;
    public AudioClip step;
    public AudioClip chop;

    [Header("Volume")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float ambientVolume = 0.25f;

    private AudioSource sfxSource;
    private AudioSource ambientSource;

    void Awake()
    {
        Instance = this;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.spatialBlend = 0f;
        sfxSource.playOnAwake = false;

        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.spatialBlend = 0f;
        ambientSource.loop = true;
        ambientSource.volume = ambientVolume;
        ambientSource.clip = ambient;

        if (ambient != null)
            ambientSource.Play();
    }

    public void PlayPickup() { Play(pickup); }
    public void PlayDrop() { Play(drop); }
    public void PlayDoorOpen() { Play(doorOpen); }
    public void PlayNpcTalk() { Play(npcTalk); }
    public void PlayGlitch() { Play(glitch); }

    public void PlayStep()
    {
        if (step != null)
            sfxSource.PlayOneShot(step, sfxVolume * 0.4f);
    }

    // A vágás hangja a dolgozó helyén szól, így távolról halkabb
    public void PlayChopAt(Vector3 position)
    {
        if (chop != null)
            AudioSource.PlayClipAtPoint(chop, position, sfxVolume);
    }

    void Play(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip, sfxVolume);
    }
}