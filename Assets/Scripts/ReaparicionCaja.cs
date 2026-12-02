using UnityEngine;

public class ReaparicionCaja : MonoBehaviour
{
    private Vector3 posInicial;
    private Rigidbody rb;

    void Start()
    {
        posInicial = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Vacio"))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = posInicial;
        }
    }
}