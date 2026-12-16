using UnityEngine;

/// <summary>Puntos del centro de la pista, en orden de carrera.</summary>
public class Pista : MonoBehaviour
{
    public Vector3[] puntos;

    public int Total { get { return puntos.Length; } }

    /// <summary>Punto i de la pista. Acepta índices negativos o mayores al total porque la pista es cerrada.</summary>
    public Vector3 Punto(int i)
    {
        return puntos[((i % Total) + Total) % Total];
    }

    /// <summary>Dirección de avance en el punto i, usando el punto anterior y el siguiente para suavizar.</summary>
    public Vector3 Direccion(int i)
    {
        return (Punto(i + 1) - Punto(i - 1)).normalized;
    }

    /// <summary>Dirección hacia la derecha de la pista en el punto i; sirve para los carriles.</summary>
    public Vector3 Lado(int i)
    {
        return Vector3.Cross(Vector3.up, Direccion(i));
    }
}
