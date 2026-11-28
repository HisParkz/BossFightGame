using SmallHedge.SoundManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class SFXForVFX
{
    public AudioClip audioClip;
    public float delay_Duration; 
}

public class PlaySFXOnVFX : MonoBehaviour
{
    public List<SFXForVFX> SFX_List;
    private void OnEnable()
    {
        PlaySound();
    }
    private void PlaySound()
    {
        for(int i = 0; i < SFX_List.Count; i++)
        {
            StartCoroutine(PlaySFX(SFX_List[i]));
        }
    }
    IEnumerator PlaySFX(SFXForVFX sfx_Set)
    {
        float delay = sfx_Set.delay_Duration;
        AudioClip audioClip = sfx_Set.audioClip;

        yield return new WaitForSeconds(delay);

        SoundManager.PlaySoundWithoutSoundType(audioClip);
    }
}
