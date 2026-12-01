using TMPro;
using System.Collections;
using UnityEngine;
using UnityEditor;

public class GemasPorRecolectar1 : MonoBehaviour
{
    public GameObject textoUI; // Arrastra aquí tu objeto de texto en el Inspector
    public float duracion = 3f;

    private void Start()
    {
        {
            textoUI.SetActive(true);
            Destroy(textoUI, duracion);
        }
    }
}
