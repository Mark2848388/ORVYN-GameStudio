using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 4.2f, -8.5f);
    public float smooth = 6f;
    void LateUpdate()
    {
        if (!target) return;
        Vector3 wanted = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, wanted, smooth * Time.deltaTime);
        Quaternion look = Quaternion.LookRotation(target.position + Vector3.up * 1.1f - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, smooth * Time.deltaTime);
    }
}
