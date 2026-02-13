using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    public void IrAJugar()
    {
        SceneManager.LoadScene("Nivel1");
    }

    public void IrAControles()
    {
        SceneManager.LoadScene("Opciones");
    }

    public void Salir()
    {
        Application.Quit();
        Debug.Log("Salir (solo funciona en el Build)");
    }
}