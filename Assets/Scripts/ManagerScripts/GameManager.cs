using UnityEngine;
using UnityEngine.Events;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public UnityEvent Event_OnWin;
    public UnityEvent Event_OnLose;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject); 
    }
    public void OnWin()
    {
        Event_OnWin.Invoke();
    }
    public void OnLose()
    {
        Event_OnLose.Invoke();
    }
}
