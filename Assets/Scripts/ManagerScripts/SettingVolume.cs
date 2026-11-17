using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;
using UnityEngine.UI;

public class SettingVolume : MonoBehaviour
{
    public KeyCode pauseKey;
    public static SettingVolume instance {  get; private set; }
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    public UnityEvent event_OnPause;

    public bool is_Open = false;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);
    }
    private void Update()
    {
        if (Input.GetKeyUp(pauseKey))
        {
            SwichOpenClose();
        }
    }
    public void SwichOpenClose()
    {
        is_Open = !is_Open;
        if(is_Open)
        {
            TimeManager.Instance.OnFreezeTime();
            VolumeManager.instance.FadeSaturation(VolumeManager.instance.freeze_ColorAdjustment, 0.2f);
        }
        else
        {
            TimeManager.Instance.OnDefaultTime();
            VolumeManager.instance.FadeSaturation(VolumeManager.instance.normal_ColorAdjustment, 0.2f);
        }
        event_OnPause.Invoke();
    }
    
    private void Start()
    {
        if (PlayerPrefs.HasKey("musicVolume") && PlayerPrefs.HasKey("sfxVolume"))
        {
            LoadVolume();
        }
        else
        {
            SetMusicVolume();
            SetSFXVolume();
        }
    }
    public void SetMusicVolume()
    {
        float volume = musicSlider.value;
        audioMixer.SetFloat("music", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    public void SetSFXVolume()
    {
        float volume = sfxSlider.value;
        audioMixer.SetFloat("sfx", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("sfxVolume", volume);
    }

    public void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVolume");
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVolume");
        SetMusicVolume();
        SetSFXVolume();
    }
}
