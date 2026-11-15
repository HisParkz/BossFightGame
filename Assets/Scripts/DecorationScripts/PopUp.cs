using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class PopUp : MonoBehaviour
{
    public static PopUp Instance { get; private set; }
    public GameObject PopUpPrefab;
    public int amount;
    public float despawn_Duration = 1f;

    public string anim_Name;
    [SerializeField] private List<GameObject> gameObj_list;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        //DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        Spawn(amount);
    }

    public void Spawn(int amount)
    {
        if(amount <= 0) { return; }
        for(int i = 0; i < amount; i++)
        {
            GameObject newObj = Instantiate(PopUpPrefab);
            newObj.transform.SetParent(gameObject.transform, true);
            newObj.gameObject.SetActive(false);

            gameObj_list.Add(newObj);

        }
    }


    public void OnPlay(Transform parent, Transform target, string newText)
    {
        GameObject entity = GetPopUp();
        if (entity == null) { Debug.Log("Not Found Entity"); return; }

        TMP_Text entity_Text = entity.GetComponentInChildren<TextMeshPro>();
        if(entity_Text == null) { Debug.Log("Not Found Text");  return; }
        
        Animator animator = entity.GetComponent<Animator>();
        if(animator == null ) { Debug.Log("Not Found Animator"); return; }

        entity.SetActive(true);
        entity.transform.position = target.position;
        Debug.Log(entity.transform.position);
        Debug.Log(target.position);
        

        entity_Text.text = newText;
        animator.Play(anim_Name);

        StartCoroutine(Despawn(despawn_Duration, entity.transform));
        Debug.Log("Start Coroutine");
    }
    private GameObject GetPopUp()
    {
        for(int i = 0;i < gameObj_list.Count;i++)
        {
            if (!gameObj_list[i].activeInHierarchy)
            {
                return gameObj_list[i];
            }
        }
        return null;
    }

    IEnumerator Despawn(float duartion, Transform entity)
    {
        Debug.Log("Working Coroutine");
        yield return new WaitForSeconds(duartion);
        entity.gameObject.SetActive(false);
        Debug.Log("End");
    }
}
