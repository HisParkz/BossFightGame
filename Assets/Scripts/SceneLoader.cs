using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public string sceneToLoadName;
    public float delay_Time = 0.5f;
    public void LoadSceneByName()
    {
        StartCoroutine(LoadAfterDelay());
    }
    IEnumerator LoadAfterDelay()
    {
        yield return new WaitForSeconds(delay_Time);
        SceneManager.LoadScene(sceneToLoadName);
    }
}
