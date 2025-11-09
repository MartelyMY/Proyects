using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Fighter/Character Data")]
/// <summary>
/// Contiene todos los datos configurables de un personaje jugable.
/// Esta información se utiliza para inicializar estadísticas, animaciones,
/// ataques y aspectos visuales del personaje.
/// </summary>
public class CharacterData : ScriptableObject
{
    // Nombre visible del personaje.
    public string characterName;

    // Velocidad de movimiento base.
    public float speed = 5f;

    // Fuerza del salto del personaje.
    public float jumpForce = 5f;

    // Salud máxima.
    public float maxHealth = 100f;

    // Altura del personaje al agacharse (para colisiones o animaciones).
    public float crouchHeight = 0.5f;

    // Sonido que se reproduce al realizar un golpe básico.
    public AudioClip punchSound;

    // Controlador de animaciones asignado al personaje.
    public RuntimeAnimatorController animatorController;

    // Imagen opcional utilizada en menús o pantallas de selección.
    public Sprite portrait;

    // Ataque básico asignado al personaje.
    public BaseAttack basicAttack;

    // Ataque especial asignado al personaje.
    public BaseAttack specialAttack;
}
