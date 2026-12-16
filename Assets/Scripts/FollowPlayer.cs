using UnityEngine;

/// <summary>Cámara que sigue al vehículo, con vista trasera o de conductor.</summary>
public class FollowPlayer : MonoBehaviour
{
    public GameObject player;  // el vehículo
    public Vector3 offset = new Vector3(0, 5, -8); // arriba/atrás
    public Vector3 driverOffset = new Vector3(-0.4f, 1.9f, 0.3f); // asiento del conductor
    private bool driverView = false;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            driverView = !driverView;
        }
    }

    // LateUpdate corre después de mover el auto, así la cámara no tiembla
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
            // El offset se rota con el auto para quedar siempre detrás aunque gire
            transform.position = player.transform.position
                               + player.transform.rotation * offset;
            transform.LookAt(player.transform.position + Vector3.up * 1.5f); // un poco arriba del piso
        }
    }
}
