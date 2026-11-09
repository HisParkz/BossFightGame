using UnityEngine;
using TMPro;

public class FPSCounter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI fpsText;
    [SerializeField] private float updateInterval = 0.5f;

    private float accumulatedTime = 0f;
    private int frameCount = 0;

    void Update()
    {
        accumulatedTime += Time.unscaledDeltaTime;
        frameCount++;

        if (accumulatedTime >= updateInterval)
        {
            int fps = Mathf.RoundToInt(frameCount / accumulatedTime);
            fpsText.text = $"FPS: {fps}";

            accumulatedTime = 0f;
            frameCount = 0;
        }
    }
}
