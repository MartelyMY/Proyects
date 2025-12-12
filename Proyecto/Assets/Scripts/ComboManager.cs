using UnityEngine;

/// <summary>
/// Gestiona el sistema de combos durante el combate.
/// Permite registrar golpes consecutivos, controlar el temporizador de combo,
/// calcular puntuación total y desbloquear logros relacionados con combos.
/// </summary>
public class ComboManager : MonoBehaviour
{
    public static ComboManager Instance; // Instancia singleton para acceso global

    [Header("Combo actual")]
    public int currentCombo = 0;         // Número de golpes consecutivos
    public float comboTimer = 0f;        // Tiempo restante antes de finalizar el combo
    public float maxComboTime = 1.4f;    // Duración máxima para mantener un combo activo

    private int totalHits = 0;           // Total de golpes registrados en la sesión
    private int totalComboScore = 0;     // Puntuación acumulada por combos

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        // Reducir temporizador de combo activo
        if (currentCombo > 0)
        {
            comboTimer -= Time.deltaTime;
            if (comboTimer <= 0)
            {
                EndCombo();
            }
        }

        // Desbloquear logro si se alcanza un combo muy alto
        if (currentCombo >= 100)
        {
            AchievementManager.Instance.Unlock(19);
        }
    }

    /// <summary>
    /// Registra un golpe exitoso, incrementa el combo y reinicia el temporizador.
    /// </summary>
    public void RegisterHit()
    {
        totalHits++;
        currentCombo++;
        comboTimer = maxComboTime;
    }

    /// <summary>
    /// Finaliza el combo actual y acumula la puntuación correspondiente.
    /// </summary>
    public void EndCombo()
    {
        if (currentCombo > 0)
        {
            totalComboScore += currentCombo * currentCombo;
            currentCombo = 0;
        }
    }

    /// <summary>
    /// Devuelve la puntuación final combinando golpes y combos.
    /// También cierra cualquier combo activo antes de calcular la puntuación.
    /// </summary>
    /// <returns>Puntuación total del combate</returns>
    public int GetFinalScore()
    {
        EndCombo();
        return totalHits + totalComboScore;
    }

    /// <summary>
    /// Reinicia todos los contadores de combos y puntuación.
    /// </summary>
    public void ResetAll()
    {
        currentCombo = 0;
        totalHits = 0;
        totalComboScore = 0;
        comboTimer = 0;
    }
}
