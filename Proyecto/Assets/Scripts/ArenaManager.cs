using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// Administra la lógica de la arena, incluyendo rondas, selección de enemigos,
/// control de muertes y envío de puntajes.
/// </summary>
public class ArenaManager : MonoBehaviour
{
    public static ArenaManager Instance; // Singleton para acceso global

    [Header("Rounds")]
    public int currentRound = 0;         // Ronda actual
    public int maxRounds = 5;            // Número máximo de rondas
    public int[] enemyList;              // Lista de enemigos por ronda
    private bool battleEnded = false;    // Indica si la batalla ha terminado
    private HashSet<int> winners;        // Registro de personajes ganadores

    private void Awake()
    {
        winners = new HashSet<int>();

        // Configurar singleton
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        // Generar lista de enemigos aleatoria si no existe
        if (enemyList == null || enemyList.Length == 0)
        {
            enemyList = new int[maxRounds];
            for (int i = 0; i < maxRounds; i++)
            {
                int[] availableEnemies = { 1, 2 };
                enemyList[i] = availableEnemies[Random.Range(0, availableEnemies.Length)];
            }
        }

        StartNextRound();
    }

    /// <summary>
    /// Inicia la siguiente ronda o finaliza la arena si se completaron todas las rondas.
    /// </summary>
    public void StartNextRound()
    {
        if (currentRound >= maxRounds)
        {
            PlayerWinsArena();
            return;
        }

        battleEnded = false;

        // Seleccionar enemigo según lista
        MatchSettings.P2character = enemyList[currentRound];
        currentRound++;

        // Reiniciar escena para generar los jugadores de nuevo
        RespawnPlayers();
    }

    /// <summary>
    /// Destruye los jugadores existentes y fuerza el respawn a través de BattleInitializer.
    /// </summary>
    private void RespawnPlayers()
    {
        foreach (var p in GameObject.FindGameObjectsWithTag("Player1"))
            Destroy(p);

        foreach (var p in GameObject.FindGameObjectsWithTag("Player2"))
            Destroy(p);

        var initializer = FindObjectOfType<BattleInitializer>();
        initializer.Start(); // Fuerza respawn de los jugadores
    }

    /// <summary>
    /// Método llamado cuando un jugador muere.
    /// Determina si continuar con la siguiente ronda o terminar la arena.
    /// </summary>
    /// <param name="player1Died">Indica si el jugador 1 murió.</param>
    public void PlayerDied(bool player1Died)
    {
        if (battleEnded) return;
        battleEnded = true;

        int finalScore = ComboManager.Instance.GetFinalScore();

        // Si es el boss secreto, finalizar inmediatamente
        if (MatchSettings.isSecretBoss)
        {
            SaveScoreAndReturnToMenu();
            return;
        }

        StartCoroutine(SendScoreAndContinue(finalScore, player1Died));
    }

    /// <summary>
    /// Guarda el puntaje y regresa al menú principal.
    /// </summary>
    private void SaveScoreAndReturnToMenu()
    {
        SceneManager.LoadScene("StartScene");
    }

    /// <summary>
    /// Envía el puntaje al servidor y continúa la arena según si murió el jugador.
    /// </summary>
    private IEnumerator SendScoreAndContinue(int score, bool player1Died)
    {
        bool wait = true;
        bool wasRecord = false;

        yield return StartCoroutine(
            FindObjectOfType<ScoreManager>().SaveScore(score, (ok, record) =>
            {
                wasRecord = record;
                wait = false;
            })
        );

        while (wait) yield return null;

        if (player1Died)
        {
            SceneManager.LoadScene("GameOverArena");
        }
        else
        {
            // Reiniciar combos para la siguiente ronda
            ComboManager.Instance.ResetAll();

            // Iniciar siguiente ronda
            StartNextRound();
        }
    }

    /// <summary>
    /// Lógica ejecutada cuando el jugador completa todas las rondas.
    /// Desbloquea logros y envía puntaje final.
    /// </summary>
    private void PlayerWinsArena()
    {
        int finalScore = ComboManager.Instance.GetFinalScore();
        StartCoroutine(SendFinalScore(finalScore));
        AchievementManager.Instance.Unlock(3);

        // Desbloqueo de logros según personaje
        if (MatchSettings.P1character == 1)
            AchievementManager.Instance.Unlock(4);

        if (MatchSettings.P1character == 2)
            AchievementManager.Instance.Unlock(5);

        if (MatchSettings.P1character == 11)
            AchievementManager.Instance.Unlock(14);

        winners.Add(MatchSettings.P1character);

        if (winners.Count >= 3)
            AchievementManager.Instance.Unlock(20);
    }

    /// <summary>
    /// Envía el puntaje final y carga la escena de victoria.
    /// </summary>
    private IEnumerator SendFinalScore(int score)
    {
        bool wait = true;

        yield return StartCoroutine(
            FindObjectOfType<ScoreManager>().SaveScore(score, (ok, isRecord) =>
            {
                wait = false;
            })
        );

        while (wait) yield return null;

        SceneManager.LoadScene("VictoryArena");
    }
}
