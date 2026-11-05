using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EventTrigger : MonoBehaviour
{
    public float delay;
    public bool start_LetsTrigger;
    public UnityEvent letsTrigger;

    public bool start_listTrigger;
    public List<UnityEvent> listTrigger;
    private void Start()
    {
        if (start_LetsTrigger)
        {
            TriggerTheEvent();
        }
    }
    public void TriggerTheEvent()
    {
        StartCoroutine(DelayTriggerTheEvent(delay));
    }
    public void ListTriggerTheEvent(int Index)
    {
        StartCoroutine(DelayListTriggerTheEvent(delay, Index));
    }

    IEnumerator DelayTriggerTheEvent(float Delay)
    {
        yield return new WaitForSeconds(Delay);
        if (letsTrigger != null)
        {
            letsTrigger.Invoke();
        }
    }
    IEnumerator DelayListTriggerTheEvent(float Delay, int Index)
    {
        yield return new WaitForSeconds(Delay);
        if (listTrigger != null)
        {
            listTrigger[Index].Invoke();
        }
    }
}
