using UnityEngine;

/// <summary>Física del auto y avance en la pista. Lo comparten el jugador y los rivales.</summary>
public class Auto : MonoBehaviour
{
    public Pista pista;
    public float velocidadMaxima = 32f;
    public float velocidadReversa = 8f;
    public float aceleracion = 13f;
    public float freno = 28f;
    public float giro = 80f;      // grados por segundo
    public float agarre = 7f;     // qué tan rápido deja de derrapar

    [HideInInspector] public float acelerador;  // -1 a 1
    [HideInInspector] public float volante;     // -1 a 1
    [HideInInspector] public int avance;        // puntos recorridos desde la meta

    private Rigidbody rb;

    /// <summary>Velocidad hacia adelante en m/s; negativa en reversa.</summary>
    public float Velocidad { get { return Vector3.Dot(rb.linearVelocity, transform.forward); } }
    /// <summary>Vueltas terminadas según los puntos recorridos.</summary>
    public int VueltasCompletas { get { return avance < 0 ? 0 : avance / pista.Total; } }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        avance = PuntoInicial();
    }

    void FixedUpdate()
    {
        bool corriendo = CarreraManager.Instance.EnCarrera;
        float gas = corriendo ? Mathf.Clamp(acelerador, -1f, 1f) : 0f;
        float vol = corriendo ? Mathf.Clamp(volante, -1f, 1f) : 0f;

        Vector3 v = transform.InverseTransformDirection(rb.linearVelocity);

        if (gas > 0f)
            v.z = Mathf.MoveTowards(v.z, velocidadMaxima * gas, aceleracion * Time.fixedDeltaTime);
        else if (gas < 0f && v.z > 0.5f)
            v.z = Mathf.MoveTowards(v.z, 0f, freno * Time.fixedDeltaTime);
        else if (gas < 0f)
            v.z = Mathf.MoveTowards(v.z, velocidadReversa * gas, aceleracion * Time.fixedDeltaTime);
        else
            v.z = Mathf.MoveTowards(v.z, 0f, 6f * Time.fixedDeltaTime);

        v.x = Mathf.Lerp(v.x, 0f, agarre * Time.fixedDeltaTime);
        rb.linearVelocity = transform.TransformDirection(v);

        // Solo gira si se está moviendo
        float factor = Mathf.Clamp(v.z / 8f, -1f, 1f);
        rb.angularVelocity = Vector3.up * (vol * factor * giro * Mathf.Deg2Rad);

        ActualizarAvance();
    }

    // Busca el punto más cercano alrededor del actual, así no se pueden saltar tramos
    void ActualizarAvance()
    {
        int mejor = avance;
        float menor = float.MaxValue;
        for (int i = avance - 5; i <= avance + 5; i++)
        {
            float d = (pista.Punto(i) - transform.position).sqrMagnitude;
            if (d < menor)
            {
                menor = d;
                mejor = i;
            }
        }
        avance = mejor;
    }

    // Los autos salen detrás de la meta, por eso el avance inicial es negativo
    int PuntoInicial()
    {
        int mejor = 0;
        for (int i = -12; i <= 0; i++)
            if ((pista.Punto(i) - transform.position).sqrMagnitude < (pista.Punto(mejor) - transform.position).sqrMagnitude)
                mejor = i;
        return mejor;
    }

    /// <summary>Pone el auto quieto en el punto de la pista donde va, mirando hacia adelante.</summary>
    public void VolverALaPista()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        Vector3 destino = pista.Punto(avance) + Vector3.up * 0.2f;
        Quaternion rotacion = Quaternion.LookRotation(pista.Direccion(avance));
        // Se mueve el Rigidbody y el Transform para que la física no lo devuelva al lugar anterior
        rb.position = destino;
        rb.rotation = rotacion;
        transform.SetPositionAndRotation(destino, rotacion);
    }
}
