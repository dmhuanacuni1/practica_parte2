using UnityEngine;

public class MetaPuzzle : MonoBehaviour
{
    public GameObject textoCompletado;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Meta"))
        {
            textoCompletado.SetActive(true);
        }
    }
}