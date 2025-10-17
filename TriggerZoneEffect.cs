using UnityEngine;

public class TriggerZoneEffect : MonoBehaviour
{
    public enum Mode { ColorShift, Damage }
    public Mode mode = Mode.ColorShift;

    public Color enterColor = Color.cyan;
    public Color exitColor = Color.white;
    public int damageOnEnter = 10;

    void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out PlayerStats stats)) return;

        if (mode == Mode.ColorShift)
        {
            if (other.TryGetComponent<Renderer>(out var r))
                r.material.color = enterColor;
            // Alternativa: activar/desactivar una luz en la escena
        }
        else if (mode == Mode.Damage)
        {
            stats.AddDamage(damageOnEnter);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out PlayerStats stats)) return;

        if (mode == Mode.ColorShift)
        {
            if (other.TryGetComponent<Renderer>(out var r))
                r.material.color = exitColor;
        }
    }
}
