using UnityEngine;

// Optional footsteps: call PlayStep from an animation event.
public class FootstepAudio : MonoBehaviour
{
    public AudioSource source;
    public AudioClip[] footstepClips;
    [Range(0f, 1f)] public float volume = 0.75f;

    public void PlayStep()
    {
        if (!source || footstepClips == null || footstepClips.Length == 0) return;
        AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
        if (clip) source.PlayOneShot(clip, volume);
    }
}