using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    [Header("Configuracion del Cuarto")]
    public string roomName = "Cuarto";
    public Light[] targetLights;
    public Renderer[] lampRenderers;

    [Header("Visuales del Switch")]
    public Transform rockerPivot;
    public Renderer indicatorLed;
    public bool startOn = true;

    [Header("Colores de Emision")]
    public Color lampOnEmission = new Color(1.0f, 0.94f, 0.80f) * 2.2f;
    public Color ledOnColor = new Color(0.2f, 0.95f, 0.35f);
    public Color ledOffColor = new Color(0.95f, 0.2f, 0.2f);

    public bool IsOn { get; private set; }

    private AudioSource audioSource;
    private static AudioClip clickClip;
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
            audioSource.volume = 0.6f;
        }

        if (clickClip == null)
            clickClip = CreateClickClip();

        SetState(startOn, playSound: false);
    }

    public void Toggle()
    {
        SetState(!IsOn, playSound: true);
    }

    public void SetState(bool on, bool playSound = false)
    {
        IsOn = on;

        if (targetLights != null)
        {
            foreach (var l in targetLights)
            {
                if (l != null) l.enabled = IsOn;
            }
        }

        if (lampRenderers != null)
        {
            foreach (var r in lampRenderers)
            {
                if (r == null) continue;
                var mat = r.material;
                if (mat == null) continue;
                if (IsOn)
                {
                    mat.EnableKeyword("_EMISSION");
                    mat.SetColor(EmissionColorId, lampOnEmission);
                }
                else
                {
                    mat.SetColor(EmissionColorId, Color.black);
                }
            }
        }

        if (rockerPivot != null)
        {
            rockerPivot.localRotation = Quaternion.Euler(IsOn ? -18f : 18f, 0f, 0f);
        }

        if (indicatorLed != null && indicatorLed.material != null)
        {
            var c = IsOn ? ledOnColor : ledOffColor;
            indicatorLed.material.SetColor(BaseColorId, c);
            indicatorLed.material.EnableKeyword("_EMISSION");
            indicatorLed.material.SetColor(EmissionColorId, c * 1.8f);
        }

        if (playSound && audioSource != null && clickClip != null)
        {
            audioSource.pitch = IsOn ? 1.12f : 0.90f;
            audioSource.PlayOneShot(clickClip);
        }
    }

    private static AudioClip CreateClickClip()
    {
        const int sampleRate = 22050;
        const int length = 650; // ~30 ms tactile click
        float[] data = new float[length];
        for (int i = 0; i < length; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 140f);
            float tone = Mathf.Sin(2f * Mathf.PI * 1600f * t) * 0.6f
                       + Mathf.Sin(2f * Mathf.PI * 420f * t) * 0.4f;
            data[i] = tone * env;
        }
        var clip = AudioClip.Create("SwitchClick", length, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
