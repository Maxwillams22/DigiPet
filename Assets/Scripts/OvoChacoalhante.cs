using UnityEngine;
using System.Collections;

public class OvoChacoalhante : MonoBehaviour
{
    public float amplitude = 10f;
    public float velocidade = 5f;
    public float duracao = 2f; // quanto tempo chacoalha

    private Quaternion rotacaoInicial;
    private bool chacoalhando = false;

    void Start()
    {
        rotacaoInicial = transform.localRotation;
    }

    public void ComecarChacoalhar()
    {
        rotacaoInicial = transform.localRotation;
        if (!chacoalhando)
            StartCoroutine(Chacoalhar());
    }

    private IEnumerator Chacoalhar()
    {
        chacoalhando = true;

        float tempo = 0f;

        while (tempo < duracao)
        {
            float angulo = Mathf.Sin(Time.time * velocidade) * amplitude;
            transform.localRotation = rotacaoInicial * Quaternion.Euler(0, angulo, 0);
            tempo += Time.deltaTime;
            yield return null;
        }

        // Volta suave à rotação original
        float t = 0f;
        Quaternion rotacaoAtual = transform.localRotation;
        while (t < 1f)
        {
            transform.localRotation = Quaternion.Slerp(rotacaoAtual, rotacaoInicial, t);
            t += Time.deltaTime * 2f; // velocidade do retorno
            yield return null;
        }

        transform.localRotation = rotacaoInicial;
        chacoalhando = false;
    }
}
