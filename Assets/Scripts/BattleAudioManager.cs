using UnityEngine;

// Step 9: central sound-effects manager for the battle prototype.
// Import audio clips into Unity and assign them in the Inspector.
public class BattleAudioManager : MonoBehaviour
{
    public static BattleAudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource effectsSource;
    public AudioSource voiceSource;

    [Header("Sound Clips")]
    public AudioClip weaponShot;
    public AudioClip reload;
    public AudioClip hit;
    public AudioClip explosion;
    public AudioClip parachuteOpen;
    public AudioClip playerHurt;
    public AudioClip victory;
    public AudioClip defeat;

    [Range(0f, 1f)] public float effectsVolume = 1f;
    [Range(0f, 1f)] public float voiceVolume = 1f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void PlayShot()       { PlayEffect(weaponShot); }
    public void PlayReload()     { PlayEffect(reload); }
    public void PlayHit()        { PlayEffect(hit); }
    public void PlayExplosion()  { PlayEffect(explosion); }
    public void PlayParachute()  { PlayEffect(parachuteOpen); }
    public void PlayPlayerHurt() { PlayEffect(playerHurt); }

    public void PlayVictory() { PlayVoice(victory); }
    public void PlayDefeat()  { PlayVoice(defeat); }

    public void PlayEffect(AudioClip clip)
    {
        if (!clip || !effectsSource) return;
        effectsSource.PlayOneShot(clip, effectsVolume);
    }

    public void PlayVoice(AudioClip clip)
    {
        if (!clip || !voiceSource) return;
        voiceSource.PlayOneShot(clip, voiceVolume);
    }

    public void SetEffectsVolume(float value)
    {
        effectsVolume = Mathf.Clamp01(value);
    }

    public void SetVoiceVolume(float value)
    {
        voiceVolume = Mathf.Clamp01(value);
    }
}