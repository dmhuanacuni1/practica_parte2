using UnityEngine;

public class Jugador3D : MonoBehaviour
{
    public float velocidad = 7f;
    public float fuerzaSalto = 8f;

    private Rigidbody rb;
    private bool enSuelo;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            enSuelo = false;
        }
    }

    void FixedUpdate()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 direccion = new Vector3(x, 0f, z).normalized;
        Vector3 velocidadObjetivo = direccion * velocidad;
        rb.linearVelocity = new Vector3(velocidadObjetivo.x, rb.linearVelocity.y, velocidadObjetivo.z);
    }

    void OnCollisionStay(Collision col)
    {
        if (col.gameObject.CompareTag("Suelo"))
        {
            enSuelo = true;
        }
    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Suelo"))
        {
            enSuelo = false;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Vacio"))
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = posicionInicial;
            transform.rotation = rotacionInicial;
        }
    }
}