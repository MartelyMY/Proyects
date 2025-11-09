using System.Collections.Generic;

/// <summary>
/// Clase estática usada como contenedor temporal de datos del jugador
/// mientras el juego está en ejecución. 
/// 
/// No persiste entre sesiones y no debe usarse para guardar datos a largo plazo.
/// </summary>
public static class CurrentPlayer
{
    /// <summary>
    /// ID único del jugador. Lo asigna el backend al iniciar sesión.
    /// </summary>
    public static int id;

    /// <summary>
    /// Nombre de usuario del jugador.
    /// </summary>
    public static string username;

    /// <summary>
    /// Email del jugador (si está disponible).
    /// </summary>
    public static string email;

    /// <summary>
    /// Lista de IDs de personajes desbloqueados.
    /// </summary>
    public static List<int> unlockedCharacters = new List<int>();

    /// <summary>
    /// Lista de IDs de logros desbloqueados.
    /// </summary>
    public static List<int> unlockedAchievements = new List<int>();

    /// <summary>
    /// Puntuación más alta del jugador.
    /// </summary>
    public static int highestScore = 0;
}
