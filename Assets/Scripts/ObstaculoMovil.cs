using UnityEngine;

public class ObstaculoMovil : MonoBehaviour
{
    public Vector3 puntoA = new Vector3(-6f, 0.5f, 0f);
    public Vector3 puntoB = new Vector3(6f, 0.5f, 0f);
    public float velocidad = 2f;

    private void Update()
    {
        float dificultad = 1 + (Time.timeSinceLevelLoad / 30f);
        float t = Mathf.PingPong(Time.time * velocidad * dificultad, 1f);
        transform.position = Vector3.Lerp(puntoA, puntoB, t);
    }
}