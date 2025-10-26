using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public abstract class BaseAttack : ScriptableObject
{
    public float damage = 10f;
    public float range = 1f;
    public float cooldown = 0.5f;
    public bool isRanged = false;
    public bool isSpirit = false;

    public abstract void PerformAttack(PlayerController player, Transform origin);
} 