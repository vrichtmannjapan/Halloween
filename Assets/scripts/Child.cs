using UnityEngine;
using System.Collections;

public class Child : MonoBehaviour
{
    public string[] favoriteCandies;
    [SerializeField] private float changeSpawnerVelocity;

    public void CheckCollisionWithCandy(GameObject candy)
    {
        RectTransform childRect = GetComponent<RectTransform>();
        RectTransform candyRect = candy.GetComponent<RectTransform>();
        ChildSpawner spawner = transform.parent.parent.GetComponent<ChildSpawner>();

        if (IsOverlapping(childRect, candyRect) && spawner.checkIsFrontChilds(this.gameObject))
        {
            Candy candyScript = candy.GetComponent<Candy>();
            if (candyScript != null)
            {
                if (LikesCandy(candyScript.candyType) && !candyScript.isHitted)
                {
                    candyScript.isHitted = true;
                    Animator animator = GetComponentInChildren<Animator>();
                    if (animator != null)
                    {
                        animator.SetBool("eat", true);
                    }

                    GameObject childScore = Resources.Load<GameObject>("childrens/child_score");
                    Vector3 pos = new Vector3(transform.parent.position.x - 0.3f, transform.parent.position.y + 1.6f, transform.parent.position.z);
                    Instantiate(childScore, pos, Quaternion.identity, spawner.transform);

                    spawner.currentScore += 200;
                    spawner.scoreText.text = spawner.currentScore.ToString();
                    // EatCandy();
                    // Destroy(candy);
                }
                else
                {
                    Debug.Log("Child does not like this candy.");
                }
            }
            else
            {
                Debug.LogWarning("Candy script not found on candy object.");
            }
        }
        else
        {
            Debug.Log("No overlap between child and candy.");
        }
    }

    private void OnDrawGizmos()
    {
        RectTransform rt = GetComponent<RectTransform>();
        if (rt == null) return;

        Vector3[] corners = new Vector3[4];
        rt.GetWorldCorners(corners);

        Gizmos.color = Color.red;
        for (int i = 0; i < 4; i++)
        {
            Gizmos.DrawLine(corners[i], corners[(i + 1) % 4]);
        }
    }

    private bool IsOverlapping(RectTransform a, RectTransform b)
    {
        Vector3[] aCorners = new Vector3[4];
        Vector3[] bCorners = new Vector3[4];

        a.GetWorldCorners(aCorners);
        b.GetWorldCorners(bCorners);

        Rect rectA = new Rect(aCorners[0], aCorners[2] - aCorners[0]);
        Rect rectB = new Rect(bCorners[0], bCorners[2] - bCorners[0]);

        return rectA.Overlaps(rectB);

    }

    private bool LikesCandy(string type)
    {
        foreach (string favorite in favoriteCandies)
        {
            if (favorite == type)
                return true;
        }
        return false;
    }

    public void EatCandy()
    {

        if (transform.parent != null && transform.parent.parent != null)
        {
            ChildSpawner spawner = transform.parent.parent.GetComponent<ChildSpawner>();
            if (spawner != null)
            {
               spawner.CheckSpawEnemies(this.gameObject);

            }
             Destroy(gameObject);
        }
    }
}
