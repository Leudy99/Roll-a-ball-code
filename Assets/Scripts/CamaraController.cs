using UnityEngine;

public class CamaraController : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 12f, -12f);

    private void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
        transform.LookAt(target);
    }
}