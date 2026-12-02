using UnityEngine;

public class EnemigoPerseguidor : MonoBehaviour
{
    public Transform objetivo;
    public float velocidad = 4f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (objetivo == null) return;

        Vector3 direccion = objetivo.position - transform.position;
        direccion.y = 0f; // Mantiene el movimiento solo en el plano horizontal
        direccion.Normalize();

        rb.linearVelocity = new Vector3(direccion.x * velocidad, rb.linearVelocity.y, direccion.z * velocidad);
    }
}