using UnityEngine;

public class ControlPuzzle3D : MonoBehaviour
{
    public GameObject barrera;
    public GameObject cajaLiviana;

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject == cajaLiviana)
        {
            barrera.SetActive(false);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == cajaLiviana)
        {
            barrera.SetActive(true);
        }
    }
}