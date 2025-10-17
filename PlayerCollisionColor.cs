using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class PlayerCollisionColor : MonoBehaviour
{
    [Header("Colores")]
    public Color hitColor = new Color(1f, 0.35f, 0.35f); // rojo suave
    private Color originalColor;

    private Renderer rend;
    private int activeCollisions = 0; // Para gestionar múltiples contactos

    void Awake()
    {
        rend = GetComponent<Renderer>();
        originalColor = rend.material.color;
    }

    void OnCollisionEnter(Collision col)
    {
        // Ignora triggers (por si algún collider está en modo trigger)
        if (col.collider.isTrigger) return;

        activeCollisions++;
        rend.material.color = hitColor;

        // (Opcional) Debug:
        // Debug.Log($"Player colisiona con: {col.gameObject.name} | contactos activos: {activeCollisions}");
    }

    void OnCollisionExit(Collision col)
    {
        if (col.collider.isTrigger) return;

        activeCollisions = Mathf.Max(0, activeCollisions - 1);
        if (activeCollisions == 0)
        {
            rend.material.color = originalColor;
        }

        // (Opcional) Debug:
        // Debug.Log($"Player sale de colisión con: {col.gameObject.name} | contactos activos: {activeCollisions}");
    }
}
