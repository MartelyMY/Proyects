using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Gestiona la escena del boss, asignando el jugador y el boss
/// y manejando la finalización del combate con desbloqueos y logros.
/// </summary>
public class BossSceneManager : MonoBehaviour
{
    /// <summary>
    /// ID del boss que se enfrentará al jugador.
    /// </summary>
    public int bossId = 11;

    /// <summary>
    /// IDs de los personajes seleccionables para el jugador 1.
    /// </summary>
    public int[] selectableIds = { 1, 2 };

    void Start()
    {
        // Elegir aleatoriamente el personaje de P1
        MatchSettings.P1character = selectableIds[Random.Range(0, selectableIds.Length)];

        // Asignar el boss
        MatchSettings.P2character = bossId;

        // Activar modo boss
        MatchSettings.isSecretBoss = true;

        Debug.Log("BossScene -> P1=" + MatchSettings.P1character + " P2=" + MatchSettings.P2character);
    }

    /// <summary>
    /// Llamado cuando el boss es derrotado.
    /// Desbloquea el personaje si se usó ataque especial y actualiza logros.
    /// Luego regresa al menú principal.
    /// </summary>
    /// <param name="killedWithSpecial">Indica si la derrota se realizó con ataque especial.</param>
    public void OnBossKilled(bool killedWithSpecial)
    {
        if (killedWithSpecial)
        {
            // Guardar desbloqueo en PlayerPrefs
            PlayerPrefs.SetInt("character_" + bossId + "_unlocked", 1);
            PlayerPrefs.Save();

            // Desbloquear logro relacionado
            AchievementManager.Instance.Unlock(17);
        }

        // Desbloquear logro general de derrotar al boss
        AchievementManager.Instance.Unlock(16);

        // Salir del modo boss y volver al menú principal
        MatchSettings.isSecretBoss = false;
        SceneManager.LoadScene("StartScene");
    }
}
