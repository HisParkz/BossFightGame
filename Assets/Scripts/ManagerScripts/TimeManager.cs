using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }
    public float time_Scaler = 1f;
    public float default_Time = 1f;
    public float freeze_Time = 0f;
    public float slow_Time = 0.25f;
    public float fast_Time = 2f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }
    private void Update()
    {
        if (Input.GetMouseButtonDown(1))
        {
            OnSlowTime();
        }
        if (Input.GetMouseButtonUp(1))
        {
            OnDefaultTime();
        }
    }
    public bool IfPause()
    {
        if(time_Scaler <= 0)
        {
            return true;
        }
        return false;
    }
    public void OnDefaultTime()
    {
        time_Scaler = default_Time;
    }
    public void OnFreezeTime()
    {
        time_Scaler = freeze_Time;
    }
    public void OnSlowTime()
    {
        time_Scaler = slow_Time;
    }
    public void OnFastTime()
    {
        time_Scaler = fast_Time;
    }
}
