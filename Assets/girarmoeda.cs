using UnityEngine;

public class girarmoeda : MonoBehaviour
{
    public float velocidadeRotacao = 100f;
    public Vector3 direcaoRotacao = new Vector3(0, 1, 0); // Gira no eixo Y

    void Update()
    {
        // Rotaciona a moeda continuamente
        transform.Rotate(direcaoRotacao * velocidadeRotacao * Time.deltaTime);
    }
}