using UnityEngine;

public class AnimationController : MonoBehaviour
{
    public void Destroy(){
        Destroy(this.transform.parent.gameObject);
    }
}
