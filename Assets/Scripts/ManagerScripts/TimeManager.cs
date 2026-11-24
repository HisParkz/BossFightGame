using UnityEngine;

public class TimeManager : MonoBehaviour
{
    public static TimeManager Instance { get; private set; }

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
        if(Time.timeScale <= 0)
        {
            return true;
        }
        return false;
    }
    public void OnDefaultTime()
    {
        Time.timeScale = default_Time;
    }
    public void OnFreezeTime()
    {
        Time.timeScale = freeze_Time;
    }
    public void OnSlowTime()
    {
        Time.timeScale = slow_Time;
    }
    public void OnFastTime()
    {
        Time.timeScale = fast_Time;
    }
}
