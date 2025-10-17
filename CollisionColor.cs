using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class CollisionColor : MonoBehaviour
{
    Color original;
    Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
        original = rend.material.color;
    }

    void OnCollisionEnter(Collision col)
    {
        Debug.Log($"{name} colisionó con: {col.gameObject.name}");
        rend.material.color = Random.ColorHSV(0f, 1f, 0.6f, 1f, 0.6f, 1f);
    }

    void OnCollisionExit(Collision col)
    {
        // Vuelve al color original al dejar de colisionar
        rend.material.color = original;
    }
}
