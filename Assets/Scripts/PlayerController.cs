using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 15f;      // velocidad de avance
    public float turnSpeed = 60f;  // grados por segundo
    public float xRange = 8f;      // mitad del ancho util de la carretera
    private float horizontalInput;
    private float forwardInput;

    void Update()
    {
        // A/D o ←/→  y  W/S o ↑/↓  (valores de -1 a 1)
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");

        // Avanzar o retroceder en su propio eje Z
        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);
        // Girar sobre el eje Y solo si el vehiculo se mueve
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * forwardInput * Time.deltaTime);

        // No salir de la carretera
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -xRange, xRange);
        transform.position = pos;
    }
}
