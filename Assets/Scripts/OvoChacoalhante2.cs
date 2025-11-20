using UnityEngine;
using System.Collections;

public class OvoChacoalhante2 : MonoBehaviour
{
    public Transform objetoChacoalhante; // modelo 3D que vai chacoalhar
    public float amplitude = 10f;
    public float velocidade = 5f;
    public float duracao = 2f; // quanto tempo chacoalha

    private Quaternion rotacaoInicial;
    private bool chacoalhando = false;

    void Start()
    {
        if (objetoChacoalhante == null)
        {
            Debug.LogError("❗ Objeto Chacoalhante não definido!");
        }
        else
        {
            rotacaoInicial = objetoChacoalhante.localRotation;
        }
    }

    public void ComecarChacoalhar()
    {
        if (objetoChacoalhante == null) return;

        rotacaoInicial = objetoChacoalhante.localRotation;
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
            objetoChacoalhante.localRotation = rotacaoInicial * Quaternion.Euler(angulo, 0, 0);
            tempo += Time.deltaTime;
            yield return null;
        }

        // Voltar suave para rotação original
        float t = 0f;
        Quaternion rotacaoAtual = objetoChacoalhante.localRotation;
        while (t < 1f)
        {
            objetoChacoalhante.localRotation = Quaternion.Slerp(rotacaoAtual, rotacaoInicial, t);
            t += Time.deltaTime * 2f; // velocidade do retorno
            yield return null;
        }

        objetoChacoalhante.localRotation = rotacaoInicial;
        chacoalhando = false;
    }
}
