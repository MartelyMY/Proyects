using UnityEngine;
using TMPro;
using System;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Controla la interfaz de reasignación de controles para los jugadores.
/// Permite modificar las teclas asignadas a las acciones y reflejar los cambios en la UI.
/// </summary>
public class ControlsMenu : MonoBehaviour
{
    [Header("P1 UI")]
    public TMP_Text p1UpText;
    public TMP_Text p1DownText;
    public TMP_Text p1BlockText;
    public TMP_Text p1BasicText;
    public TMP_Text p1SpecialText;
    public TMP_Text p1LeftText;
    public TMP_Text p1RightText;

    [Header("P2 UI")]
    public TMP_Text p2UpText;
    public TMP_Text p2DownText;
    public TMP_Text p2BlockText;
    public TMP_Text p2BasicText;
    public TMP_Text p2SpecialText;
    public TMP_Text p2LeftText;
    public TMP_Text p2RightText;

    [Header("Other")]
    public TMP_Text waitingText; // Texto que indica al usuario que debe presionar una tecla

    private Action<KeyCode> onKeySelected; // Callback que se ejecuta al detectar una tecla nueva

    private void Start()
    {
        InputManager.Load(); // Cargar controles guardados
        RefreshUI(); // Actualizar la UI con las teclas actuales
        waitingText.text = ""; // Limpiar mensaje de espera
    }

    private void Update()
    {
        // Si estamos esperando que el jugador pulse una tecla, revisamos input
        if (onKeySelected != null)
            DetectKeyPress();
    }

    /// <summary>
    /// Detecta la tecla presionada y llama al callback correspondiente.
    /// </summary>
    private void DetectKeyPress()
    {
        foreach (KeyCode k in Enum.GetValues(typeof(KeyCode)))
        {
            if (Input.GetKeyDown(k))
            {
                onKeySelected.Invoke(k);
                onKeySelected = null;

                waitingText.text = "Tecla asignada";

                InputManager.Save(); // Guardar cambios
                RefreshUI(); // Actualizar la UI
                break;
            }
        }
    }

    /// <summary>
    /// Actualiza todos los textos de la UI para reflejar las teclas actuales asignadas.
    /// </summary>
    private void RefreshUI()
    {
        p1UpText.text = InputManager.P1_Up.ToString();
        p1DownText.text = InputManager.P1_Down.ToString();
        p1BlockText.text = InputManager.P1_Block.ToString();
        p1BasicText.text = InputManager.P1_Basic.ToString();
        p1SpecialText.text = InputManager.P1_Special.ToString();
        p1LeftText.text = InputManager.P1_Left.ToString();
        p1RightText.text = InputManager.P1_Right.ToString();

        p2UpText.text = InputManager.P2_Up.ToString();
        p2DownText.text = InputManager.P2_Down.ToString();
        p2BlockText.text = InputManager.P2_Block.ToString();
        p2BasicText.text = InputManager.P2_Basic.ToString();
        p2SpecialText.text = InputManager.P2_Special.ToString();
        p2LeftText.text = InputManager.P2_Left.ToString();
        p2RightText.text = InputManager.P2_Right.ToString();
    }

    // ----- Métodos públicos conectables a los botones de reasignación -----

    public void Rebind_P1_Up()      => StartRebind(k => InputManager.P1_Up = k,      "Pulsa nueva tecla para Saltar (P1)");
    public void Rebind_P1_Down()    => StartRebind(k => InputManager.P1_Down = k,    "Pulsa nueva tecla para Agacharse (P1)");
    public void Rebind_P1_Block()   => StartRebind(k => InputManager.P1_Block = k,   "Pulsa nueva tecla para Bloquear (P1)");
    public void Rebind_P1_Basic()   => StartRebind(k => InputManager.P1_Basic = k,   "Pulsa nueva tecla para Ataque (P1)");
    public void Rebind_P1_Special() => StartRebind(k => InputManager.P1_Special = k, "Pulsa nueva tecla para Especial (P1)");
    public void Rebind_P1_Left()    => StartRebind(k => InputManager.P1_Left = k,    "Pulsa nueva tecla para la Izquierda (P1)");
    public void Rebind_P1_Right()   => StartRebind(k => InputManager.P1_Right = k,   "Pulsa nueva tecla para la Derecha (P1)");

    public void Rebind_P2_Up()      => StartRebind(k => InputManager.P2_Up = k,      "Pulsa nueva tecla para Saltar (P2)");
    public void Rebind_P2_Down()    => StartRebind(k => InputManager.P2_Down = k,    "Pulsa nueva tecla para Agacharse (P2)");
    public void Rebind_P2_Block()   => StartRebind(k => InputManager.P2_Block = k,   "Pulsa nueva tecla para Bloquear (P2)");
    public void Rebind_P2_Basic()   => StartRebind(k => InputManager.P2_Basic = k,   "Pulsa nueva tecla para Ataque (P2)");
    public void Rebind_P2_Special() => StartRebind(k => InputManager.P2_Special = k, "Pulsa nueva tecla para Especial (P2)");
    public void Rebind_P2_Left()    => StartRebind(k => InputManager.P2_Left = k,    "Pulsa nueva tecla para la Izquierda (P2)");
    public void Rebind_P2_Right()   => StartRebind(k => InputManager.P2_Right = k,   "Pulsa nueva tecla para la Derecha (P2)");

    /// <summary>
    /// Inicia el proceso de reasignación de tecla y muestra mensaje de espera.
    /// </summary>
    /// <param name="callback">Callback a ejecutar cuando se detecta la nueva tecla.</param>
    /// <param name="message">Mensaje que se muestra en pantalla mientras se espera la tecla.</param>
    void StartRebind(Action<KeyCode> callback, string message)
    {
        onKeySelected = callback;
        waitingText.text = message;
    }

    /// <summary>
    /// Vuelve a la escena de opciones.
    /// </summary>
    public void GoToOptions()
    {
        SceneManager.LoadScene("OptionsScene");
    }
}
