using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneStarter : MonoBehaviour
{
    // Update se llama una vez por frame
    void Update()
    {
        // Comprueba si se ha presionado la tecla Enter/Return
        if (Input.GetKeyDown(KeyCode.Return))
        {
            // Carga la escena principal del menú
            SceneManager.LoadScene("MenuScene");
        }
    }
}
