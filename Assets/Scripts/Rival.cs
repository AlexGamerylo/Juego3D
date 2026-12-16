using UnityEngine;

/// <summary>Conduce solo siguiendo los puntos de la pista por su carril.</summary>
public class Rival : MonoBehaviour
{
    public float carril = 0f;   // metros a la derecha (+) o izquierda (-) del centro

    private Auto auto;
    private float tiempoAtascado;

    void Start()
    {
        auto = GetComponent<Auto>();
    }

    void FixedUpdate()
    {
        if (!CarreraManager.Instance.EnCarrera) return;

        // Apunta más lejos cuanto más rápido va
        int adelante = 3 + Mathf.RoundToInt(auto.Velocidad * 0.1f);
        auto.volante = Angulo(auto.avance + adelante) / 20f;

        // Frena un poco si viene una curva cerrada
        float curva = Mathf.Abs(Angulo(auto.avance + adelante + 4));
        auto.acelerador = Mathf.Lerp(1f, 0.55f, (curva - 12f) / 40f);

        // Si se queda trabado, vuelve a la pista
        tiempoAtascado = Mathf.Abs(auto.Velocidad) < 2f ? tiempoAtascado + Time.fixedDeltaTime : 0f;
        if (tiempoAtascado > 2.5f)
        {
            tiempoAtascado = 0f;
            auto.VolverALaPista();
        }
    }

    float Angulo(int punto)
    {
        Vector3 objetivo = auto.pista.Punto(punto) + auto.pista.Lado(punto) * carril;
        Vector3 direccion = objetivo - transform.position;
        direccion.y = 0f;
        return Vector3.SignedAngle(transform.forward, direccion, Vector3.up);
    }
}
