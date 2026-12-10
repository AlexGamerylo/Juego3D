using UnityEngine;

// Guarda los puntos del centro de la pista, en orden de carrera
public class Pista : MonoBehaviour
{
    public Vector3[] puntos;

    public int Total { get { return puntos.Length; } }

    // La pista es cerrada: después del último punto vuelve al primero
    public Vector3 Punto(int i)
    {
        return puntos[((i % Total) + Total) % Total];
    }

    public Vector3 Direccion(int i)
    {
        return (Punto(i + 1) - Punto(i - 1)).normalized;
    }

    public Vector3 Lado(int i)
    {
        return Vector3.Cross(Vector3.up, Direccion(i));
    }
}
