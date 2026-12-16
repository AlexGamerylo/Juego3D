using UnityEngine;

/// <summary>Lee el teclado y maneja el auto del jugador; también el sonido del motor y de los choques.</summary>
public class Jugador : MonoBehaviour
{
    public AudioSource motor;
    public AudioSource efectos;
    public AudioClip sonidoChoque;

    private Auto auto;

    void Start()
    {
        auto = GetComponent<Auto>();
    }

    void Update()
    {
        auto.acelerador = Input.GetAxis("Vertical");
        auto.volante = Input.GetAxis("Horizontal");

        // R devuelve el auto al centro de la pista
        if (Input.GetKeyDown(KeyCode.R) && CarreraManager.Instance.EnCarrera)
            auto.VolverALaPista();

        // El motor suena más agudo con la velocidad
        motor.pitch = 0.7f + Mathf.Abs(auto.Velocidad) / auto.velocidadMaxima * 1.3f;
    }

    void OnCollisionEnter(Collision choque)
    {
        if (choque.relativeVelocity.magnitude > 5f)
            efectos.PlayOneShot(sonidoChoque);
    }
}
