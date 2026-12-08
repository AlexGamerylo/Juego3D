using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject player;  // el vehículo
    public Vector3 offset = new Vector3(0, 5, -8); // arriba/atrás
    public Vector3 driverOffset = new Vector3(-0.4f, 1.9f, 0.3f); // asiento del conductor
    private bool driverView = false;

    void Update()
    {
        // C cambia entre camara trasera y vista de conductor
        if (Input.GetKeyDown(KeyCode.C))
        {
            driverView = !driverView;
        }
    }

    void LateUpdate()
    {
        if (driverView)
        {
            transform.position = player.transform.position
                               + player.transform.rotation * driverOffset;
            transform.rotation = player.transform.rotation;
        }
        else
        {
            // Detrás del vehículo, girando con él
            transform.position = player.transform.position
                               + player.transform.rotation * offset;
            // Mirar al vehículo (un poco arriba del piso)
            transform.LookAt(player.transform.position + Vector3.up * 1.5f);
        }
    }
}
