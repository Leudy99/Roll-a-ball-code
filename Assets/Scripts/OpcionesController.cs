using UnityEngine;
using UnityEngine.SceneManagement;

public class OpcionesController : MonoBehaviour
{
    public void VolverAlMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}