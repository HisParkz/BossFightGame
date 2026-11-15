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
    [SerializeField] private float transitionDuration = 0.5f;

    private Coroutine activeLerpCoroutine;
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
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            FadeSaturation(slow_ColorAdjustment, transitionDuration);
        }
        if (Input.GetMouseButtonUp(1))
        {
            FadeSaturation(normal_ColorAdjustment, transitionDuration);
        }
    }

    

    public void FadeSaturation(float targetSaturation, float duration)
    {
        if (colorAdjustments == null) return;

        if (activeLerpCoroutine != null)
        {
            StopCoroutine(activeLerpCoroutine);
        }

        activeLerpCoroutine = StartCoroutine(LerpSaturationRoutine(targetSaturation, duration));
    }

    private IEnumerator LerpSaturationRoutine(float targetValue, float duration)
    {
        float startValue = colorAdjustments.saturation.value;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Use unscaledDeltaTime so transitions still run when timeScale is 0 or 0.25
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            colorAdjustments.saturation.value = Mathf.Lerp(startValue, targetValue, t);
            yield return null;
        }

        colorAdjustments.saturation.value = targetValue;
        activeLerpCoroutine = null;
    }
}
