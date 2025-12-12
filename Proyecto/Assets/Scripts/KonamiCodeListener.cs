using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Networking;
using System;

/// <summary>
/// Detecta la secuencia de Konami en teclado y activa el modo Secret Boss.
/// </summary>
public class KonamiCodeListener : MonoBehaviour
{
    private KeyCode[] konamiCode;      // Secuencia de teclas a detectar
    private int index = 0;              // Posición actual en la secuencia
    private int[] defaultCharacters = new int[] { 1, 2 }; // Personajes disponibles si no hay login

    private void Start()
    {
        // Definir secuencia Konami: arriba, arriba, abajo, abajo, izquierda, derecha, izquierda, derecha, J, K
        konamiCode = new KeyCode[]
        {
            KeyCode.UpArrow, KeyCode.UpArrow,
            KeyCode.DownArrow, KeyCode.DownArrow,
            KeyCode.LeftArrow, KeyCode.RightArrow,
            KeyCode.LeftArrow, KeyCode.RightArrow,
            KeyCode.J, // Bloqueo
            KeyCode.K  // Ataque básico
        };
    }

    private void Update()
    {
        // Comprobar si la tecla pulsada coincide con la secuencia
        if (Input.GetKeyDown(konamiCode[index]))
        {
            index++;

            // Secuencia completa detectada
            if (index >= konamiCode.Length)
            {
                Debug.Log("Konami Code detected!");
                ActivateSecretBoss();
                index = 0;
            }
        }
        else if (Input.anyKeyDown)
        {
            // Reiniciar si se pulsa otra tecla
            index = 0;
        }
    }

    /// <summary>
    /// Activa el modo Secret Boss y prepara la batalla.
    /// </summary>
    private void ActivateSecretBoss()
    {
        MatchSettings.isSecretBoss = true;
        StartBossFight(); 
    }

    /// <summary>
    /// Selecciona un personaje para el jugador 1 y carga la escena BossScene.
    /// Considera si el jugador está logueado y sus personajes desbloqueados.
    /// </summary>
    private void StartBossFight()
    {
        int selectedP1 = -1;

        // Si no hay usuario logueado, usar solo los personajes predeterminados
        if (PlayerDataManager.Instance.currentUser == null ||
            PlayerDataManager.Instance.currentUser.id_usuario == 0)
        {
            selectedP1 = defaultCharacters[UnityEngine.Random.Range(0, defaultCharacters.Length)];
        }
        else
        {
            // Obtener personajes desbloqueados del usuario
            List<CharacterUnlockData> unlocked = PlayerDataManager.Instance.unlockedCharacters;

            if (unlocked == null || unlocked.Count == 0)
            {
                selectedP1 = defaultCharacters[UnityEngine.Random.Range(0, defaultCharacters.Length)];
            }
            else
            {
                // Filtrar solo los desbloqueados
                List<int> ids = new List<int>();
                foreach (var c in unlocked)
                    if (c.unlocked == "S")
                        ids.Add(c.id_personaje);

                // Fallback si no hay ninguno
                if (ids.Count == 0)
                    ids = new List<int>(defaultCharacters);

                selectedP1 = ids[UnityEngine.Random.Range(0, ids.Count)];
            }
        }

        // Guardar datos para la BossScene
        BossData.P1 = selectedP1;
        BossData.Boss = 11;

        Debug.Log($"KONAMI → BossFight iniciado. P1={selectedP1}, Boss=11");

        AchievementManager.Instance.Unlock(15);

        // Cargar escena de batalla contra el boss
        UnityEngine.SceneManagement.SceneManager.LoadScene("BossScene");
    }
}
