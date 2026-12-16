using UnityEngine;

/// <summary>Conducción simple de la práctica inicial (escena Prototype 1).</summary>
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;      // velocidad de avance
    public float turnSpeed = 60f;  // grados por segundo
    public float xRange = 8f;      // mitad del ancho útil de la carretera
    private float horizontalInput;
    private float forwardInput;

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);
        // Se multiplica por forwardInput para que solo gire si avanza, como un auto real
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * forwardInput * Time.deltaTime);

        // Limita X para no salir de la carretera
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -xRange, xRange);
        transform.position = pos;
    }
}
