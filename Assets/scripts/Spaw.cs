using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class Spaw : MonoBehaviour
{
    public float scale = 2f;

    public IEnumerator ChangeChildSpawner(float timer, GameObject currentSpaw, GameObject[] spawPoints){
        yield return new WaitForSeconds(timer);

        if (currentSpaw.transform.childCount == 0)
        {
            Debug.Log("Current spawn não tem filhos para mover.");
            yield break;
        }

        GameObject childObject = currentSpaw.transform.GetChild(0).gameObject;
        Child child = currentSpaw.GetComponentInChildren<Child>();

        int nextIndex = checkNextSpawFree(currentSpaw, spawPoints);
        if(nextIndex >= 0)
        {
             GameObject nextSpaw = spawPoints[nextIndex];

            if(child != null && childObject != null && nextSpaw.transform.childCount == 0)
            {
                Spaw spawData = nextSpaw.GetComponent<Spaw>();
                float nextSpawScale = spawData != null ? spawData.scale : 1f;

                childObject.transform.SetParent(nextSpaw.transform);
                childObject.transform.localPosition = Vector3.zero;
                childObject.transform.localScale = new Vector3(nextSpawScale, nextSpawScale, nextSpawScale);

                if(nextIndex > 2){
                    StartCoroutine(ChangeChildSpawner(timer, nextSpaw, spawPoints));
                }
            }
        }
    }

    private int checkNextSpawFree(GameObject currentSpaw, GameObject[] spawPoints)
    {
        for (int i = 0; i < spawPoints.Length; i++)
        {
            if (spawPoints[i] == currentSpaw)
            {
                if(i > 2){
                    int nextIndex = 0;

                    if(i > 3){
                        nextIndex = i - 1;
                    }else{
                        int firstFrontIndex = checkFrontSpawFree(spawPoints);

                        if(firstFrontIndex <= 2 && firstFrontIndex != -1){
                            GameObject childAnimator = currentSpaw.transform.GetChild(0).gameObject;
                            Animator animator = childAnimator.GetComponentInChildren<Animator>();
                            if (animator != null)
                            {
                                animator.SetBool("standby", true);
                            }
                        }

                        return firstFrontIndex;
                    }
                    return nextIndex;
                }else{
                    return i;
                }

            }
        }

        return 0;
    }

    private int checkFrontSpawFree(GameObject[] spawPoints)
    {
        for (int i = 0; i <= 2; i++)
        {
           if(spawPoints[i].transform.childCount == 0)
           {
                return i;
           }
        }

        return -1;
    }
}
