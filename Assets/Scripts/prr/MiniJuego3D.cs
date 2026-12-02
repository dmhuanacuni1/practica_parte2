using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MiniJuego3D : MonoBehaviour
{
    public float velocidad = 7f;
    public float fuerzaSalto = 10f;
    public Text textoMonedas;
    public Text textoVidas;
    public GameObject textoVictoria;
    public GameObject textoDerrota;

    private Rigidbody rb;
    private bool enSuelo;
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private int monedas = 0;
    private int vidas = 3;
    private bool terminado = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
        ActualizarUI();
    }

    void Update()
    {
        if (terminado) return;

        if (Input.GetKeyDown(KeyCode.Space) && enSuelo)
        {
            rb.AddForce(Vector3.up * fuerzaSalto, ForceMode.Impulse);
            enSuelo = false;
        }
    }

    void FixedUpdate()
    {
        if (terminado)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 direccion = new Vector3(x, 0f, z).normalized * velocidad;
        rb.linearVelocity = new Vector3(direccion.x, rb.linearVelocity.y, direccion.z);
    }

    void OnCollisionStay(Collision col)
    {
        if (col.contacts.Length > 0 && col.contacts[0].normal.y > 0.5f)
        {
            enSuelo = true;
        }
    }

    void OnCollisionExit(Collision col)
    {
        enSuelo = false;
    }

    void OnCollisionEnter(Collision col)
    {
        if (terminado) return;

        if (col.gameObject.CompareTag("Enemigo"))
        {
            PerderVida();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (terminado) return;

        if (other.CompareTag("Moneda"))
        {
            monedas++;
            Destroy(other.gameObject);
            ActualizarUI();

            if (monedas >= 6)
            {
                terminado = true;
                textoVictoria.SetActive(true);
            }
        }
        else if (other.CompareTag("Peligro"))
        {
            PerderVida();
        }
        else if (other.CompareTag("Vacio"))
        {
            Reaparecer();
        }
    }

    void PerderVida()
    {
        vidas--;
        ActualizarUI();

        if (vidas <= 0)
        {
            terminado = true;
            textoDerrota.SetActive(true);
            Invoke("ReiniciarEscena", 2.5f);
        }
        else
        {
            Reaparecer();
        }
    }

    void Reaparecer()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;
    }

    void ReiniciarEscena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void ActualizarUI()
    {
        textoMonedas.text = "Monedas: " + monedas + " / 6";
        textoVidas.text = "Vidas: " + vidas;
    }
}
