using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Clase estática que almacena la configuración global de la partida.
/// Contiene información de los personajes seleccionados y modos de juego.
/// </summary>
public static class MatchSettings
{
    /// <summary>
    /// ID del personaje seleccionado por el jugador 1.
    /// </summary>
    public static int P1character;

    /// <summary>
    /// ID del personaje seleccionado por el jugador 2 o enemigo.
    /// </summary>
    public static int P2character;

    /// <summary>
    /// Indica si el juego se encuentra en modo Arena.
    /// </summary>
    public static bool isArenaMode = false;

    /// <summary>
    /// Indica si se está jugando una batalla contra un boss secreto.
    /// </summary>
    public static bool isSecretBoss = false;

    /// <summary>
    /// Indica si el boss secreto ha sido desbloqueado.
    /// </summary>
    public static bool secretBossUnlocked = false;
}
