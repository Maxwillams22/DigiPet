using UnityEngine;

public class ConfiguracaoCameraDigimon : MonoBehaviour
{
    [Header("Enquadramento")]
    public Vector3 offset = new Vector3(0f, 2f, -6f);
    public float margemEscala = 1.5f;

    [Header("Movimento")]
    public float suavidadeMovimento = 5f;

    [Header("Limites de Distancia")]
    public float distanciaMinima = 5f;
}
