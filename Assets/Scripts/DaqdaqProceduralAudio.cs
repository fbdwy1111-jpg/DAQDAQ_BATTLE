using UnityEngine;

// Generates lightweight procedural sound effects at runtime whenever BattleAudioManager
// does not have imported AudioClip assets assigned yet.
[RequireComponent(typeof(BattleAudioManager))]
public class DaqdaqProceduralAudio : MonoBehaviour
{
    private const int SampleRate = 22050;

    private void Awake()
    {
        BattleAudioManager manager = GetComponent<BattleAudioManager>();
        if (!manager) return;

        if (!manager.effectsSource)
        {
            AudioSource fx = gameObject.AddComponent<AudioSource>();
            fx.playOnAwake = false;
            fx.spatialBlend = 0f;
            manager.effectsSource = fx;
        }

        if (!manager.voiceSource)
        {
            AudioSource voice = gameObject.AddComponent<AudioSource>();
            voice.playOnAwake = false;
            voice.spatialBlend = 0f;
            manager.voiceSource = voice;
        }

        if (!manager.weaponShot) manager.weaponShot = CreateShotClip();
        if (!manager.reload) manager.reload = CreateReloadClip();
        if (!manager.hit) manager.hit = CreateHitClip();
        if (!manager.explosion) manager.explosion = CreateExplosionClip();
        if (!manager.playerHurt) manager.playerHurt = CreateHurtClip();
        if (!manager.victory) manager.victory = CreateToneSequence("Victory", new[] { 523.25f, 659.25f, 783.99f }, 0.14f);
        if (!manager.defeat) manager.defeat = CreateToneSequence("Defeat", new[] { 329.63f, 261.63f, 196.00f }, 0.18f);
    }

    private static AudioClip CreateShotClip()
    {
        int length = Mathf.RoundToInt(SampleRate * 0.16f);
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / SampleRate;
            float env = Mathf.Exp(-t * 28f);
            float noise = Random.Range(-1f, 1f);
            float punch = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(190f, 55f, t / 0.16f) * t);
            data[i] = Mathf.Clamp((noise * 0.65f + punch * 0.55f) * env, -1f, 1f);
        }
        return BuildClip("Procedural_WeaponShot", data);
    }

    private static AudioClip CreateReloadClip()
    {
        int length = Mathf.RoundToInt(SampleRate * 0.28f);
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / SampleRate;
            float click1 = Mathf.Exp(-Mathf.Abs(t - 0.05f) * 90f) * Random.Range(-0.8f, 0.8f);
            float click2 = Mathf.Exp(-Mathf.Abs(t - 0.20f) * 75f) * Mathf.Sin(2f * Mathf.PI * 520f * t);
            data[i] = Mathf.Clamp(click1 * 0.7f + click2 * 0.5f, -1f, 1f);
        }
        return BuildClip("Procedural_Reload", data);
    }

    private static AudioClip CreateHitClip()
    {
        int length = Mathf.RoundToInt(SampleRate * 0.08f);
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / SampleRate;
            float env = Mathf.Exp(-t * 45f);
            data[i] = Mathf.Sin(2f * Mathf.PI * 1150f * t) * env * 0.6f;
        }
        return BuildClip("Procedural_Hit", data);
    }

    private static AudioClip CreateExplosionClip()
    {
        int length = Mathf.RoundToInt(SampleRate * 0.55f);
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / SampleRate;
            float env = Mathf.Exp(-t * 5.2f);
            float rumble = Mathf.Sin(2f * Mathf.PI * Mathf.Lerp(95f, 32f, t / 0.55f) * t);
            float noise = Random.Range(-1f, 1f);
            data[i] = Mathf.Clamp((rumble * 0.5f + noise * 0.65f) * env, -1f, 1f);
        }
        return BuildClip("Procedural_Explosion", data);
    }

    private static AudioClip CreateHurtClip()
    {
        int length = Mathf.RoundToInt(SampleRate * 0.14f);
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / SampleRate;
            float env = Mathf.Exp(-t * 22f);
            data[i] = Mathf.Sin(2f * Mathf.PI * 140f * t) * env * 0.65f;
        }
        return BuildClip("Procedural_PlayerHurt", data);
    }

    private static AudioClip CreateToneSequence(string clipName, float[] freqs, float noteDuration)
    {
        int noteSamples = Mathf.RoundToInt(SampleRate * noteDuration);
        float[] data = new float[noteSamples * freqs.Length];
        for (int n = 0; n < freqs.Length; n++)
        {
            for (int i = 0; i < noteSamples; i++)
            {
                float t = (float)i / SampleRate;
                float env = Mathf.Exp(-t * 6f);
                data[n * noteSamples + i] = Mathf.Sin(2f * Mathf.PI * freqs[n] * t) * env * 0.45f;
            }
        }
        return BuildClip("Procedural_" + clipName, data);
    }

    private static AudioClip BuildClip(string clipName, float[] data)
    {
        AudioClip clip = AudioClip.Create(clipName, data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
