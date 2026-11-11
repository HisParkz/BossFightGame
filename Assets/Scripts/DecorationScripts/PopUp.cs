using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class PopUp : MonoBehaviour
{
    public static PopUp Instance { get; private set; }
    public GameObject PopUpPrefab;
    public int amount;

    public string anim_Name;

    [SerializeField] private List<GameObject> gameObj_list;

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
            newObj.transform.SetParent(gameObject.transform, false);
            newObj.gameObject.SetActive(false);

            gameObj_list.Add(newObj);

        }
    }


    public void OnPlay(Transform parent, Transform target)
    {
        GameObject entity = GetPopUp();
        if(entity == null ) { return; }
        
        Animator animator = target.GetComponent<Animator>();
        if(animator == null ) { return; }

        entity.transform.SetParent(target, false);

        
        animator.Play(anim_Name);
        AnimatorStateInfo stateInfo = animator.GetCurrentAnimatorStateInfo(0);
        float duration = stateInfo.length;

        StartCoroutine(Despawn(duration, target, entity.transform));
    }
    private GameObject GetPopUp()
    {
        for(int i = 0;i < gameObj_list.Count;i++)
        {
            if (!gameObj_list[i].activeInHierarchy)
            {
                gameObj_list[i].SetActive(true);
                return gameObj_list[i];
            }
        }
        return null;
    }

    IEnumerator Despawn(float duartion, Transform parent, Transform entity)
    {
        yield return new WaitForSeconds(duartion);
        entity.SetParent(parent, false);
        entity.gameObject.SetActive(false);
    }
}
