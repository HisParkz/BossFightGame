using SmallHedge.SoundManager;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    
    public bool is_MainCondition_To_Result = false;
    public FactionType faction;
    public float max_Health = 100f;
    private float health;

    public SoundType soundType;

    [SerializeField] private bool is_Immortal = false;
    [SerializeField] private bool is_Dead = false;

    [SerializeField] private Slider slider;
    [SerializeField] private float bar_Duration;

    public UnityEvent Event_OnDead;

    public bool Is_Dead { get { return is_Dead; } private set { is_Dead = value; } }

    private void Start()
    {
        OnSetHealth();
    }
    private void OnSetHealth()
    {
        health = max_Health;
        Debug.Log($"{gameObject.name} has {health}!");
    }
    public void OnIncreaseHealth(float amount = 1)
    {
        if (is_Dead) { return; }

        float start_Health = health;

        health += amount;
        if(health >= max_Health) {  health = max_Health; }
        Debug.Log($"{gameObject.name} gain {amount} Hp! | Current Hp : { health}");
        OnCheckCondition();

        UpdateBar(start_Health, health);
        PlayPopUp(amount);
    }
    public void OnDecreaseHealth(float amount = 1)
    {
        if (is_Dead) { return; }

        SoundManager.PlaySound(soundType, SoundManager.instance.GetSource());

        float start_Health = health;

        health -= amount;
        if(health <= 0) {  health = 0; }
        Debug.Log($"{gameObject.name} lose {amount} Hp!| Current Hp : {health}");
        OnCheckCondition();

        UpdateBar(start_Health, health);
        PlayPopUp(amount);
    }
    private void OnCheckCondition()
    {
        if(!is_Immortal && health <= 0)
        {
            OnDead();
        }
    }
    private void OnDead()
    {
        if (is_Dead) { return; }
        is_Dead = true;
        Event_OnDead.Invoke();
        Debug.Log($"{gameObject.name} has Dead!");


        if (is_MainCondition_To_Result)
        {
            if(faction == FactionType.Player && GameManager.Instance != null)
            {
                GameManager.Instance.Event_OnLose.Invoke();
            }
            else if(faction == FactionType.Enemy && GameManager.Instance != null )
            {
                GameManager.Instance.Event_OnWin.Invoke();
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        Entity entity = collision.gameObject.GetComponent<Entity>();
        if(entity == null) { return; }

        if(entity.faction != faction)
        {
            OnDecreaseHealth(entity.damage);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        Entity entity = other.gameObject.GetComponent<Entity>();
        if (entity == null) { return; }

        if (entity.faction != faction)
        {
            OnDecreaseHealth(entity.damage);
        }
    }


    Coroutine coroutine_Bar;
    private void UpdateBar(float start_Health, float end_Health)
    {
        if(slider == null) { return;}
        slider.maxValue = max_Health;

        if (coroutine_Bar != null)
        {
            StopCoroutine(coroutine_Bar);
        }

        coroutine_Bar = StartCoroutine(LerpBar(start_Health, end_Health));


    }

    private void PlayPopUp(float amount)
    {
        if(PopUp.Instance != null)
        {
            PopUp.Instance.OnPlay(PopUp.Instance.transform, transform, amount.ToString());
        }
    }
    IEnumerator LerpBar(float start_Health, float end_Health)
    {
        Debug.Log(start_Health);
        Debug.Log(end_Health);
        float timeElapsed = 0f;
        while (timeElapsed < bar_Duration)
        {
            timeElapsed += Time.deltaTime * TimeManager.Instance.time_Scaler;
            float t = Mathf.Clamp01(timeElapsed / bar_Duration);

            slider.value = Mathf.Lerp(start_Health, end_Health, t);
            yield return null;
        }
        slider.value = end_Health;
        coroutine_Bar = null;
    }
}
