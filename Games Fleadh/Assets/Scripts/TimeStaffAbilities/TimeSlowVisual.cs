using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TimeSlowVisual : MonoBehaviour
{
    [Range(0.01f, 1f)] [SerializeField] private float minTimeScale = 0.2f;
    [SerializeField] private Color maxBlueTint = new Color(0.3f, 0.6f, 1f);
    [SerializeField] private float maxExposureBoost = 0.5f;
    [SerializeField] private float maxVignetteIntensity = 0.4f;
    [SerializeField] private float maxChromaticIntensity = 0.1f;

    private ColorAdjustments colorAdjustments;
    private Vignette vignette;
    private ChromaticAberration chromaticAberration;

    private void Awake()
    {
        var profile = GetComponent<Volume>().profile;
        profile.TryGet(out colorAdjustments);
        profile.TryGet(out vignette);
        profile.TryGet(out chromaticAberration);
    }

    private void Update()
    {
        float timeSlowIntensity = Mathf.InverseLerp(1f, minTimeScale, Time.timeScale);
        colorAdjustments.colorFilter.value = Color.Lerp(Color.white, maxBlueTint, timeSlowIntensity);
        colorAdjustments.postExposure.value = Mathf.Lerp(0f, maxExposureBoost, timeSlowIntensity);
        vignette.intensity.value = Mathf.Lerp(0f, maxVignetteIntensity, timeSlowIntensity);
        chromaticAberration.intensity.value = Mathf.Lerp(0f, maxChromaticIntensity, timeSlowIntensity);
    }
}
