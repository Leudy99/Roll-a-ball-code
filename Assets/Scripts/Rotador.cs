using UnityEngine;

public class Rotador : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(15f, 30f, 45f);

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}
