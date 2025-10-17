using UnityEngine;

public class Collectible : MonoBehaviour
{
    public int value = 1;

    void OnTriggerEnter(Collider other)
    {
        // Solo el jugador puede recoger
        if (other.gameObject.layer != LayerMask.NameToLayer("Player")) return;

        Debug.Log($"Recolectado +{value} por {other.name}");
        // Aquí podrías sumar a una variable de PlayerStats si quieres
        Destroy(gameObject);
    }
}
