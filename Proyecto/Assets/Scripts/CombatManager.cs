using UnityEngine;
using System.Collections;

/// <summary>
/// Maneja la lógica del combate en modo normal.
/// Controla el fin del combate, guarda puntuaciones y determina el ganador.
/// </summary>
public class CombatManager : MonoBehaviour
{
    public static CombatManager Instance;        // Instancia singleton para acceso global

    private ScoreManager scoreManager;            // Referencia al gestor de puntuaciones
    private bool combatEnded = false;            // Evita la ejecución múltiple de fin de combate

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        scoreManager = FindObjectOfType<ScoreManager>();

        if (scoreManager == null)
            Debug.LogError("ScoreManager no encontrado en la escena.");
    }

    /// <summary>
    /// Método llamado por PlayerController cuando un jugador muere en modo normal.
    /// </summary>
    /// <param name="player1Died">Indica si el jugador 1 ha muerto.</param>
    public void OnPlayerDeath(bool player1Died)
    {
        if (combatEnded) return;
        combatEnded = true;

        StartCoroutine(HandleCombatEnd(player1Died));
    }

    /// <summary>
    /// Coroutine que gestiona el fin del combate.
    /// Guarda la puntuación y determina el ganador antes de cargar la escena correspondiente.
    /// </summary>
    /// <param name="player1Died">Indica si el jugador 1 ha muerto.</param>
    private IEnumerator HandleCombatEnd(bool player1Died)
    {
        // Obtener puntuación final desde el ComboManager
        int score = ComboManager.Instance.GetFinalScore();
        MatchResult.finalScore = score;

        bool waiting = true;

        // Guardar la puntuación mediante ScoreManager
        yield return StartCoroutine(
            scoreManager.SaveScore(score, (ok, isRecord) =>
            {
                MatchResult.isRecord = isRecord;
                waiting = false;
            })
        );

        while (waiting) yield return null;

        // Determinar ganador
        MatchResult.player1Won = !player1Died;

        // Decidir la escena a cargar según el modo de juego
        if (MatchSettings.isSecretBoss)
        {
            // En modo boss, volver al menú principal
            UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
            yield break;
        }

        if (MatchSettings.isArenaMode)
        {
            // En modo arena, ArenaManager gestiona la siguiente acción
            yield break;
        }

        // En combate normal, cargar la escena final
        UnityEngine.SceneManagement.SceneManager.LoadScene("FinalScene");
    }
}

/// <summary>
/// Almacena los resultados del combate para ser utilizados en la escena final.
/// </summary>
public static class MatchResult
{
    public static bool player1Won;     // True si P1 ganó el combate
    public static int finalScore;       // Puntuación final del combate
    public static bool isRecord;        // Indica si se estableció un récord
}
