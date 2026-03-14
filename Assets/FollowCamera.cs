using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    //kameranın konumu arabanın konumuyla aynı olmalıdır
    [SerializeField] GameObject thingToFollow;
    void LateUpdate()
    {
        transform.position = thingToFollow.transform.position + new Vector3(0, 0, -10);
    }
}
