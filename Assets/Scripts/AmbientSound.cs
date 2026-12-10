using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class AmbientSound : MonoBehaviour
{
    [Header("Sonido Ambiental Tranquilo")]
    [Range(0f, 1f)]
    [SerializeField] private float volume = 0.22f;
    [SerializeField] private bool playOnStart = true;

    private AudioSource source;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.spatialBlend = 0f; // Ambiente 2D uniforme en toda la casa
        source.loop = true;
        source.playOnAwake = false;
        source.volume = volume;
        source.clip = GenerateCalmAmbientClip();
    }

    private void Start()
    {
        if (playOnStart && source != null && source.clip != null)
            source.Play();
    }

    private void OnValidate()
    {
        if (source != null) source.volume = volume;
    }

    // Genera un loop limpio de 12 segundos: acorde calido Cmaj9 suave + brisa tenue (sin cortes al repetir)
    private static AudioClip GenerateCalmAmbientClip()
    {
        const int sampleRate = 22050;
        const float duration = 12f;
        int totalSamples = (int)(sampleRate * duration);
        float[] data = new float[totalSamples];

        // Frecuencias exactas ajustadas a ciclos enteros en 12s para loop perfecto sin clics
        float[] baseFreqs = { 130.8333f, 196.0f, 293.6667f, 329.6667f, 493.8333f };
        float[] gains     = { 0.30f,     0.22f,  0.14f,     0.12f,     0.06f     };
        float[] lfoRates  = { 1f / 12f,  2f / 12f, 1f / 6f, 1f / 12f,  3f / 12f  };

        // Filtro pasa-bajos simple para brisa ambiental muy suave
        float noiseLow = 0f;
        var rng = new System.Random(42);

        for (int i = 0; i < totalSamples; i++)
        {
            float t = (float)i / sampleRate;
            float pad = 0f;

            for (int n = 0; n < baseFreqs.Length; n++)
            {
                float breath = 0.65f + 0.35f * Mathf.Sin(2f * Mathf.PI * lfoRates[n] * t + n * 1.1f);
                pad += Mathf.Sin(2f * Mathf.PI * baseFreqs[n] * t) * gains[n] * breath;
            }

            float white = (float)(rng.NextDouble() * 2.0 - 1.0);
            noiseLow = noiseLow * 0.985f + white * 0.015f;
            float breeze = noiseLow * 0.16f * (0.7f + 0.3f * Mathf.Sin(2f * Mathf.PI * (1f / 12f) * t));

            // Crossfade sutil en los extremos para garantizar continuidad absoluta
            float fade = 1f;
            if (i < 400) fade = i / 400f;
            else if (i > totalSamples - 400) fade = (totalSamples - i) / 400f;

            data[i] = Mathf.Clamp((pad * 0.55f + breeze) * fade, -0.95f, 0.95f);
        }

        var clip = AudioClip.Create("Ambiente_Tranquilo", totalSamples, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
