using UnityEngine;

/// <summary>
/// Clase estática para manejar la configuración de controles del jugador.
/// Permite definir teclas por defecto, guardarlas y cargarlas usando PlayerPrefs.
/// </summary>
public static class InputManager
{
    // ===== TECLAS POR DEFECTO P1 =====
    public static KeyCode P1_Up = KeyCode.W;
    public static KeyCode P1_Down = KeyCode.S;
    public static KeyCode P1_Left = KeyCode.A;
    public static KeyCode P1_Right = KeyCode.D;
    public static KeyCode P1_Block = KeyCode.K;
    public static KeyCode P1_Basic = KeyCode.J;
    public static KeyCode P1_Special = KeyCode.L;

    // ===== TECLAS POR DEFECTO P2 =====
    public static KeyCode P2_Up = KeyCode.UpArrow;
    public static KeyCode P2_Down = KeyCode.DownArrow;
    public static KeyCode P2_Left = KeyCode.LeftArrow;
    public static KeyCode P2_Right = KeyCode.RightArrow;
    public static KeyCode P2_Block = KeyCode.X;
    public static KeyCode P2_Basic = KeyCode.Z;
    public static KeyCode P2_Special = KeyCode.C;

    // ===== CARGA AUTOMÁTICA AL INICIAR =====
    static InputManager()
    {
        Load();
    }

    /// <summary>
    /// Guarda todas las teclas configuradas en PlayerPrefs.
    /// </summary>
    public static void Save()
    {
        SaveKey("P1_Up", P1_Up);
        SaveKey("P1_Down", P1_Down);
        SaveKey("P1_Left", P1_Left);
        SaveKey("P1_Right", P1_Right);
        SaveKey("P1_Block", P1_Block);
        SaveKey("P1_Basic", P1_Basic);
        SaveKey("P1_Special", P1_Special);

        SaveKey("P2_Up", P2_Up);
        SaveKey("P2_Down", P2_Down);
        SaveKey("P2_Left", P2_Left);
        SaveKey("P2_Right", P2_Right);
        SaveKey("P2_Block", P2_Block);
        SaveKey("P2_Basic", P2_Basic);
        SaveKey("P2_Special", P2_Special);
    }

    /// <summary>
    /// Carga todas las teclas configuradas desde PlayerPrefs.
    /// Si no existe, utiliza las teclas por defecto.
    /// </summary>
    public static void Load()
    {
        P1_Up = LoadKey("P1_Up", KeyCode.W);
        P1_Down = LoadKey("P1_Down", KeyCode.S);
        P1_Left = LoadKey("P1_Left", KeyCode.A);
        P1_Right = LoadKey("P1_Right", KeyCode.D);
        P1_Block = LoadKey("P1_Block", KeyCode.K);
        P1_Basic = LoadKey("P1_Basic", KeyCode.J);
        P1_Special = LoadKey("P1_Special", KeyCode.L);

        P2_Up = LoadKey("P2_Up", KeyCode.UpArrow);
        P2_Down = LoadKey("P2_Down", KeyCode.DownArrow);
        P2_Left = LoadKey("P2_Left", KeyCode.LeftArrow);
        P2_Right = LoadKey("P2_Right", KeyCode.RightArrow);
        P2_Block = LoadKey("P2_Block", KeyCode.X);
        P2_Basic = LoadKey("P2_Basic", KeyCode.Z);
        P2_Special = LoadKey("P2_Special", KeyCode.C);
    }

    /// <summary>
    /// Guarda una sola tecla en PlayerPrefs.
    /// </summary>
    /// <param name="name">Nombre de la clave en PlayerPrefs.</param>
    /// <param name="key">Tecla a guardar.</param>
    private static void SaveKey(string name, KeyCode key)
    {
        PlayerPrefs.SetInt(name, (int)key);
    }

    /// <summary>
    /// Carga una sola tecla desde PlayerPrefs.
    /// </summary>
    /// <param name="name">Nombre de la clave en PlayerPrefs.</param>
    /// <param name="defaultKey">Tecla por defecto si no existe valor guardado.</param>
    /// <returns>Tecla cargada desde PlayerPrefs o la por defecto.</returns>
    private static KeyCode LoadKey(string name, KeyCode defaultKey)
    {
        return (KeyCode)PlayerPrefs.GetInt(name, (int)defaultKey);
    }
}
