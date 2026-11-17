using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class VolumeManager : MonoBehaviour
{
    public static VolumeManager instance;

    [SerializeField] private Volume postProcessVolume;

    [Header("Color Adjustment")]
    public ColorAdjustments colorAdjustments;
    public float normal_ColorAdjustment = 0f;
    public float slow_ColorAdjustment = -75f;
    public float freeze_ColorAdjustment = -100f;

    [Header("Lens Distortion")]
    public LensDistortion lensDistortion;
    public float normal_Intensity = 0f;
    public float slow_Intensity = -0.5f;


    [SerializeField] private float transitionDuration = 0.5f;

    private Coroutine colorAdjustments_Coroutine;
    private Coroutine lensDistortion_Coroutine;
    private float lastTimeScaler = -1f; // Tracks state changes

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (postProcessVolume.profile.TryGet(out colorAdjustments))
        {
            colorAdjustments.saturation.overrideState = true;
        }
        if (postProcessVolume.profile.TryGet(out lensDistortion))
        {
            lensDistortion.intensity.overrideState = true;
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            FadeSaturation(slow_ColorAdjustment, transitionDuration);
            FadeLensIntensity(slow_Intensity, transitionDuration);
        }
        if (Input.GetMouseButtonUp(1))
        {
            FadeSaturation(normal_ColorAdjustment, transitionDuration);
            FadeLensIntensity(normal_Intensity, transitionDuration);
        }
    }

    

    public void FadeSaturation(float targetSaturation, float duration)
    {
        if (colorAdjustments == null) return;

        if (colorAdjustments_Coroutine != null)
        {
            StopCoroutine(colorAdjustments_Coroutine);
        }

        colorAdjustments_Coroutine = StartCoroutine(LerpSaturationRoutine(targetSaturation, duration));
    }

    private IEnumerator LerpSaturationRoutine(float targetValue, float duration)
    {
        float startValue = colorAdjustments.saturation.value;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            colorAdjustments.saturation.value = Mathf.Lerp(startValue, targetValue, t);
            yield return null;
        }

        colorAdjustments.saturation.value = targetValue;
        colorAdjustments_Coroutine = null;
    }
    public void FadeLensIntensity(float targetLens, float duration)
    {
        if (lensDistortion == null) return;

        if (lensDistortion_Coroutine != null)
        {
            StopCoroutine(lensDistortion_Coroutine);
        }

        lensDistortion_Coroutine = StartCoroutine(LerpLensIntensityRoutine(targetLens, duration));
    }
    private IEnumerator LerpLensIntensityRoutine(float targetValue, float duration)
    {
        float startValue = lensDistortion.intensity.value;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            lensDistortion.intensity.value = Mathf.Lerp(startValue, targetValue, t);
            yield return null;
        }

        lensDistortion.intensity.value = targetValue;
        lensDistortion_Coroutine = null;
    }
}
