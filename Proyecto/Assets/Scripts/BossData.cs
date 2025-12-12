using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Clase estática para almacenar los datos del combate de boss.
/// Mantiene la referencia al jugador 1 y al boss actual.
/// </summary>
public static class BossData
{
    /// <summary>
    /// ID del jugador 1 que participará en la escena de boss.
    /// Inicialmente -1, debe asignarse antes de cargar la escena.
    /// </summary>
    public static int P1 = -1;

    /// <summary>
    /// ID del boss que se enfrentará al jugador 1.
    /// Por defecto 11.
    /// </summary>
    public static int Boss = 11; 
}
