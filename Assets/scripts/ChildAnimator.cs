using UnityEngine;

public class ChildAnimator : MonoBehaviour
{
   public void EatCandy()
   {
        Transform parent = transform.parent;
        if (parent != null)
        {
            Child childScript = parent.GetComponent<Child>();
            if (childScript != null)
            {
                childScript.EatCandy();
            }
        }
   }
}
