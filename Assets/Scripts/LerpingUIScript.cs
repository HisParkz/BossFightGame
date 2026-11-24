using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class LerpingUIScript : MonoBehaviour
{
    [Header("Rect")]
    public RectTransform rectTransform;
    
    private Coroutine current_Position_Coroutine;
    private Coroutine current_Rotation_Coroutine;
    private Coroutine current_Size_Coroutine;
    private Coroutine current_Reset_Coroutine;
    public bool isClick;

    [Header("Position")]
    public bool is_Position_Lerp;
    public float position_Current_duration;
    public float position_Start_Duration;
    public float position_end_Duration;

    public List<Vector2> position_List;

    [Header("Rotation")]
    public bool is_Rotation_Lerp;
    public float rotation_Current_duration;
    public float rotation_Start_Duration;
    public float rotation_end_Duration;

    public List<Vector3> rotation_List;

    [Header("Size")]
    public bool is_Size_Lerp;
    public float size_Current_duration;
    public float size_Start_Duration;
    public float size_end_Duration;

    public List<Vector3> size_List;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
    }
    public void SetIsClick(bool state)
    {
        isClick = state;
    }
    public void OnActivateLerp()
    {
        isClick = !isClick;

        if (current_Reset_Coroutine != null)
        {
            StopCoroutine(current_Reset_Coroutine);
            current_Reset_Coroutine = null;
        }

        if (is_Position_Lerp)
        {
            OnLerpPosition();
        }
        if (is_Rotation_Lerp)
        {
            OnLerpRotation();
        }
        if (is_Size_Lerp)
        {
            OnLerpSize();
        }
    }
    public void OnLerpPosition()
    {
        if (current_Position_Coroutine != null) StopCoroutine(current_Position_Coroutine);
        if (isClick)
        {
            position_Current_duration = position_Start_Duration;
            current_Position_Coroutine = StartCoroutine(LerpPosition());
        }
        else
        {
            position_Current_duration = position_end_Duration;
            current_Position_Coroutine = StartCoroutine(LerpPosition());
        }

    }
    public void OnLerpRotation()
    {
        if (current_Rotation_Coroutine != null) StopCoroutine(current_Rotation_Coroutine);
        if (isClick)
        {
            rotation_Current_duration = rotation_Start_Duration;
            current_Rotation_Coroutine = StartCoroutine(LerpRotation());
        }
        else
        {
            rotation_Current_duration = rotation_end_Duration;
            current_Rotation_Coroutine = StartCoroutine(LerpRotation());
        }
    }
    public void OnLerpSize()
    {
        if (current_Size_Coroutine != null) StopCoroutine(current_Size_Coroutine);
        if (isClick)
        {
            size_Current_duration = size_Start_Duration;
            current_Size_Coroutine = StartCoroutine(LerpSize());
        }
        else
        {
            size_Current_duration = size_end_Duration;
            current_Size_Coroutine = StartCoroutine(LerpSize());
        }
    }
    public void OnLerpToOriginal()
    {
        StopActiveTransitions();

        if (current_Reset_Coroutine != null) StopCoroutine(current_Reset_Coroutine);
        current_Reset_Coroutine = StartCoroutine(LerpToOriginal());
    }
    private void StopActiveTransitions()
    {
        if (current_Position_Coroutine != null) { StopCoroutine(current_Position_Coroutine); current_Position_Coroutine = null; }
        if (current_Rotation_Coroutine != null) { StopCoroutine(current_Rotation_Coroutine); current_Rotation_Coroutine = null; }
        if (current_Size_Coroutine != null) { StopCoroutine(current_Size_Coroutine); current_Size_Coroutine = null; }
    }
    IEnumerator LerpPosition()
    {
        if (position_List == null || position_List.Count < 2)
        {
            current_Position_Coroutine = null;
            yield break;
        }

        if (isClick)
        {
            for (int current_Index = 0; current_Index < position_List.Count - 1; current_Index++)
            {
                float elapsedTime = 0f;

                Vector2 startPos = position_List[current_Index];
                Vector2 endPos = position_List[current_Index + 1];

                while (elapsedTime < position_Current_duration)
                {
                    if (current_Index < position_List.Count)
                    {
                        elapsedTime += Time.unscaledDeltaTime;
                        float linearT = Mathf.Clamp01(elapsedTime / position_Current_duration);
                        float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                        rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
                        yield return null;
                    }
                }
                rectTransform.anchoredPosition = endPos;
            }
        }
        else
        {
            for (int current_Index = position_List.Count - 1; current_Index > 0; current_Index--)
            {
                float elapsedTime = 0f;

                Vector2 startPos = position_List[current_Index];
                Vector2 endPos = position_List[current_Index - 1];

                while (elapsedTime < position_Current_duration)
                {
                    if (current_Index < position_List.Count)
                    {
                        elapsedTime += Time.unscaledDeltaTime;
                        float linearT = Mathf.Clamp01(elapsedTime / position_Current_duration);
                        float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                        rectTransform.anchoredPosition = Vector2.Lerp(startPos, endPos, smoothT);
                        yield return null;
                    }
                }
                rectTransform.anchoredPosition = endPos;
            }
        }
        current_Position_Coroutine = null;
    }
    IEnumerator LerpRotation()
    {
        if (rotation_List == null || rotation_List.Count < 2)
        {
            current_Rotation_Coroutine = null;
            yield break;
        }

        if (isClick)
        {
            for (int current_Index = 0; current_Index < rotation_List.Count - 1; current_Index++)
            {
                float elapsedTime = 0f;

                Vector3 startRot = rotation_List[current_Index];
                Vector3 endRot = rotation_List[current_Index + 1];

                while (elapsedTime < rotation_Current_duration)
                {
                    if (current_Index < rotation_List.Count)
                    {
                        elapsedTime += Time.unscaledDeltaTime;
                        float linearT = Mathf.Clamp01(elapsedTime / rotation_Current_duration);
                        float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                        rectTransform.eulerAngles = Vector3.Lerp(startRot, endRot, smoothT);
                        yield return null;
                    }
                }
                rectTransform.eulerAngles = endRot;
            }
        }
        else
        {
            for (int current_Index = rotation_List.Count - 1; current_Index > 0; current_Index--)
            {
                float elapsedTime = 0f;

                Vector3 startRot = rotation_List[current_Index];
                Vector3 endRot = rotation_List[current_Index - 1];

                while (elapsedTime < rotation_Current_duration)
                {
                    if (current_Index < rotation_List.Count)
                    {
                        elapsedTime += Time.unscaledDeltaTime;
                        float linearT = Mathf.Clamp01(elapsedTime / rotation_Current_duration);
                        float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                        rectTransform.eulerAngles = Vector3.Lerp(startRot, endRot, smoothT);
                        yield return null;
                    }
                }
                rectTransform.eulerAngles = endRot;
            }
        }
        current_Rotation_Coroutine = null;
    }
    IEnumerator LerpSize()
    {
        if (size_List == null || size_List.Count < 2)
        {
            current_Size_Coroutine = null;
            yield break;
        }

        if (isClick)
        {
            for (int current_Index = 0; current_Index < size_List.Count - 1; current_Index++)
            {
                float elapsedTime = 0f;

                Vector2 startSize = size_List[current_Index];
                Vector2 endSize = size_List[current_Index + 1];
                if (current_Index < size_List.Count)
                {
                    while (elapsedTime < size_Current_duration)
                    {
                        if (current_Index < size_List.Count)
                        {
                            elapsedTime += Time.unscaledDeltaTime;
                            float linearT = Mathf.Clamp01(elapsedTime / size_Current_duration);
                            float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                            rectTransform.localScale = Vector3.Lerp(startSize, endSize, smoothT);
                            yield return null;
                        }
                    }
                    rectTransform.localScale = endSize;
                }
            }
        }
        else
        {
            for (int current_Index = size_List.Count - 1; current_Index > 0; current_Index--)
            {
                float elapsedTime = 0f;

                Vector2 startSize = size_List[current_Index];
                Vector2 endSize = size_List[current_Index - 1];

                while (elapsedTime < size_Current_duration)
                {
                    if (current_Index < size_List.Count)
                    {
                        elapsedTime += Time.unscaledDeltaTime;
                        float linearT = Mathf.Clamp01(elapsedTime / size_Current_duration);
                        float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

                        rectTransform.localScale = Vector3.Lerp(startSize, endSize, smoothT);
                        yield return null;
                    }
                }
                rectTransform.localScale = endSize;
            }
        }
        current_Size_Coroutine = null;
    }
    IEnumerator LerpToOriginal()
    {
        float duration = 0.5f;

        bool hasPos = (position_List != null && position_List.Count > 0);
        bool hasRot = (rotation_List != null && rotation_List.Count > 0);
        bool hasSize = (size_List != null && size_List.Count > 0);

        Vector2 startPos = rectTransform.anchoredPosition;
        Vector3 startRot = rectTransform.eulerAngles;
        Vector3 startSize = rectTransform.localScale;

        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.unscaledDeltaTime;
            float linearT = Mathf.Clamp01(elapsedTime / duration);
            float smoothT = Mathf.SmoothStep(0f, 1f, linearT);

            if (hasPos) { rectTransform.anchoredPosition = Vector2.Lerp(startPos, position_List[0], smoothT); }
            if (hasRot) { rectTransform.eulerAngles = Vector3.Lerp(startRot, rotation_List[0], smoothT); }
            if (hasSize) { rectTransform.localScale = Vector2.Lerp(startSize, size_List[0], smoothT); }
            yield return null;
        }
        if (hasPos) { rectTransform.anchoredPosition = position_List[0]; }
        if (hasRot) { rectTransform.eulerAngles = rotation_List[0]; }
        if (hasSize) { rectTransform.localScale = size_List[0]; }
        isClick = false;
    }
}
