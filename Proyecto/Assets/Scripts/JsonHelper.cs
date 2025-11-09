using System;
using UnityEngine;

/// <summary>
/// Utilidad para permitir que JsonUtility deserialice arrays.
/// JsonUtility no puede leer directamente un JSON que empieza con [ ... ],
/// por lo que este helper lo envuelve temporalmente en un objeto.
/// </summary>
public static class JsonHelper
{
    /// <summary>
    /// Convierte un JSON que contiene una lista/array en un array de tipo T.
    /// Ejemplo de entrada válida: [{...}, {...}]
    /// </summary>
    /// <typeparam name="T">Tipo de dato que contiene el array.</typeparam>
    /// <param name="json">El JSON original que representa una lista.</param>
    /// <returns>Un array de objetos de tipo T.</returns>
    public static T[] FromJson<T>(string json)
    {
        // JsonUtility solo puede deserializar JSON dentro de un objeto raíz,
        // así que lo envolvemos dentro de { "array": ... } temporalmente.
        string newJson = "{\"array\":" + json + "}";

        // Deserializamos usando el wrapper para obtener el array interno.
        Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(newJson);
        return wrapper.array;
    }

    /// <summary>
    /// Clase interna usada únicamente para envolver un array en un objeto
    /// que JsonUtility pueda procesar.
    /// </summary>
    [Serializable]
    private class Wrapper<T>
    {
        public T[] array;
    }
}
