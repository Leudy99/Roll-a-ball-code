using UnityEngine;

public class ObstaculoGiratorio : MonoBehaviour
{
    public float velocidad = 100f;

    void Update()
    {
        transform.Rotate(Vector3.up * velocidad * Time.deltaTime);
    }
}
