using UnityEngine;

/// <summary>
/// Gestiona la escena de inicio. Se encarga de reiniciar estados globales como el boss secreto.
/// </summary>
public class StartSceneManager : MonoBehaviour
{
    private void Awake()
    {
        // Reinicia el estado de boss secreto al iniciar el juego
        MatchSettings.isSecretBoss = false;
        MatchSettings.secretBossUnlocked = false;

        Debug.Log("StartSceneManager: Boss secreto reiniciado.");
    }
}
