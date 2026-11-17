using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject player;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float accel = 0.2f;
    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Vector3.Lerp(
            transform.position, 
            player.transform.position + offset, 
            1f - Mathf.Exp(-accel * Time.deltaTime)
        );
    }
}
