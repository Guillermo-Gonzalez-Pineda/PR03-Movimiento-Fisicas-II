using UnityEngine;

namespace PracticaFisica
{
    public class ProjectileLauncher : MonoBehaviour
    {
        [Header("Referencia al proyectil (prefab con Rigidbody)")]
        public Rigidbody projectile;

        [Header("Parámetros de lanzamiento")]
        public float impulse = 12f;        // fuerza de impulso
        public Vector3 localDirection = Vector3.forward; // dirección local del objeto

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.X))
            {
                if (projectile == null)
                {
                    Debug.LogError("ProjectileLauncher: 'projectile' no asignado.");
                    return;
                }

                // instanciamos en la posición/orientación del lanzador
                Rigidbody rb = Instantiate(projectile, transform.position, transform.rotation);

                // Convertimos la dirección LOCAL a MUNDO (por si giras el lanzador)
                Vector3 dir = transform.TransformDirection(localDirection.normalized);

                // Impulso instantáneo
                rb.AddForce(dir * impulse, ForceMode.Impulse);
            }
        }

        // (Opcional) Para ver la dirección en la escena
        void OnDrawGizmos()
        {
            Gizmos.DrawLine(transform.position, transform.position + transform.TransformDirection(localDirection.normalized) * 2f);
        }
    }
}
