using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Fighter/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public float speed = 5f;
    public float jumpForce = 5f;
    public float maxHealth = 100f;
    public float crouchHeight = 0.5f;

    public AudioClip punchSound;
    public RuntimeAnimatorController animatorController;
    public Sprite portrait; // opcional para menú de selección

    public BaseAttack basicAttack;
    public BaseAttack specialAttack;
}
