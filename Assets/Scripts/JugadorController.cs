using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class JugadorController : MonoBehaviour
{
        public float speed = 5f;

    public TextMeshProUGUI textoContador;
    public TextMeshProUGUI textoGanar;

    public int totalColeccionables = 12;

    private Rigidbody rb;
    private int contador = 0;
    private bool juegoTerminado = false;
    public TextMeshProUGUI textoTiempo;
    public float tiempoInicial = 120f;
    private float tiempoActual;
    public string escenaSiguiente = "Menu";
    public Transform respawnPoint;


    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        contador = 0;
        ActualizarUI();

        if (textoGanar != null)
            textoGanar.text = "";

        tiempoActual = tiempoInicial;
        ActualizarTiempoUI();

    }

    private void FixedUpdate()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(moveX, 0f, moveZ);
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coleccionable"))
        {
            other.gameObject.SetActive(false);
            contador++;

            ActualizarUI();

            if (contador >= totalColeccionables && !juegoTerminado)
            {
                juegoTerminado = true;

                if (textoGanar != null)
                    textoGanar.text = "¡Ganaste!";

                StartCoroutine(VolverEn5());
            }
        }

        if (other.CompareTag("Obstaculo"))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (respawnPoint != null)
                transform.position = respawnPoint.position;
            else
                transform.position = new Vector3(0f, 0.5f, 0f);

            return;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pared"))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            if (respawnPoint != null)
                transform.position = respawnPoint.position;
            else
                transform.position = new Vector3(0f, 0.5f, 0f);
        }
    }

    private void ActualizarUI()
    {
        if (textoContador != null)
            textoContador.text = "Puntos: " + contador;
    }

    private IEnumerator VolverEn5()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene(escenaSiguiente);
    }


    private IEnumerator VolverAlMenuEn5()
    {
        yield return new WaitForSeconds(5f);
        SceneManager.LoadScene("Menu"); 
    }

    private void ActualizarTiempoUI()
    {
        if (textoTiempo != null)
            textoTiempo.text = "Tiempo: " + Mathf.CeilToInt(tiempoActual);
    }

    private void Update()
    {
        if (juegoTerminado) return;

        tiempoActual -= Time.deltaTime;

        if (tiempoActual <= 0f)
        {
            tiempoActual = 0f;
            ActualizarTiempoUI();
            Perder();
            return;
        }

        ActualizarTiempoUI();
    }

    private void Perder()
    {
        juegoTerminado = true;

        if (textoGanar != null)
            textoGanar.text = "Perdiste";

        StartCoroutine(VolverEn5());
    }

}
