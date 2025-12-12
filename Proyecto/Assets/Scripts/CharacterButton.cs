using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/// <summary>
/// Representa un botón de selección de personaje en la UI.
/// Permite mostrar el icono del personaje, manejar si está desbloqueado o bloqueado,
/// y notificar cuando el usuario selecciona el personaje.
/// </summary>
public class CharacterButton : MonoBehaviour
{
    /// <summary>
    /// Imagen que representa el icono del personaje.
    /// </summary>
    public Image icon;

    /// <summary>
    /// Referencia al componente Button para interacción.
    /// </summary>
    public Button btn;

    /// <summary>
    /// CanvasGroup utilizado para cambiar la opacidad del botón cuando está bloqueado.
    /// </summary>
    public CanvasGroup canvasGroup;

    /// <summary>
    /// ID del personaje asociado a este botón.
    /// </summary>
    public int characterId;

    /// <summary>
    /// Nombre del personaje.
    /// </summary>
    public string characterName;

    /// <summary>
    /// Acción que se invoca al seleccionar el personaje.
    /// Parámetros: ID, nombre y sprite del personaje.
    /// </summary>
    public Action<int, string, Sprite> onSelect;

    /// <summary>
    /// Indica si el personaje está bloqueado.
    /// </summary>
    private bool locked = false;

    /// <summary>
    /// Marca el botón como bloqueado, deshabilita la interacción y reduce la opacidad.
    /// </summary>
    public void SetLocked()
    {
        locked = true;
        canvasGroup.alpha = 0.25f;
        btn.interactable = false;
    }

    private void Start()
    {
        // Configura el evento OnClick para el botón
        btn.onClick.AddListener(() =>
        {
            if (!locked)
                onSelect?.Invoke(characterId, characterName, icon.sprite);
        });
    }
}
