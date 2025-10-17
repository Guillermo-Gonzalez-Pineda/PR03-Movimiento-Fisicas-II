using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PlayerControllerRB : MonoBehaviour
{
    [Header("Movimiento")]
    public float moveSpeed = 6f;   // m/s
    public float maxSpeed = 8f;    // límite de velocidad

    Rigidbody rb;
    Vector3 inputDir;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Ejes virtuales del Input Manager: Horizontal/Vertical
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        inputDir = new Vector3(h, 0f, v).normalized;
    }

    void FixedUpdate() // paso fijo de física
    {
        // Movimiento RB conservando control total
        Vector3 targetVelocity = inputDir * moveSpeed;
        Vector3 velocityChange = targetVelocity - rb.linearVelocity;
        velocityChange.y = 0f;

        // Cambiamos la velocidad de forma "física"
        rb.AddForce(velocityChange, ForceMode.VelocityChange);

        // Clamp velocidad máxima (opcional pero útil)
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVel.magnitude > maxSpeed)
        {
            Vector3 limited = flatVel.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(limited.x, rb.linearVelocity.y, limited.z);
        }
    }
}

