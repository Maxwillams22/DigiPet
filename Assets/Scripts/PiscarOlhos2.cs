using System;
using System.Collections;
using UnityEngine;

public class PiscarOlhos2 : MonoBehaviour
{
    [Serializable]
    public class AlvoOlho
    {
        public Renderer rendererDoOlho;
        public int materialIndex = 0;
        public Material materialPiscando;

        [NonSerialized] public Material[] materiaisOriginais;
    }

    public AlvoOlho[] olhos;
    public float intervaloMinimoPiscada = 3f;
    public float intervaloMaximoPiscada = 5f;
    public float duracaoPiscada = 0.15f;

    private Coroutine rotinaPiscando;
    private bool podePiscar = true;

    private void Start()
    {
        InicializarMateriaisOriginais();
        rotinaPiscando = StartCoroutine(Piscar());
    }

    private void InicializarMateriaisOriginais()
    {
        if (olhos == null)
        {
            return;
        }

        foreach (AlvoOlho olho in olhos)
        {
            if (olho != null && olho.rendererDoOlho != null)
            {
                olho.materiaisOriginais = olho.rendererDoOlho.materials;
            }
        }
    }

    private IEnumerator Piscar()
    {
        while (true)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(intervaloMinimoPiscada, intervaloMaximoPiscada));

            if (!podePiscar)
            {
                continue;
            }

            AplicarPiscada();
            yield return new WaitForSeconds(duracaoPiscada);
            RestaurarMateriaisOriginais();
        }
    }

    private void AplicarPiscada()
    {
        if (olhos == null)
        {
            return;
        }

        foreach (AlvoOlho olho in olhos)
        {
            if (!OlhoValido(olho))
            {
                continue;
            }

            Material[] materiaisPiscando = (Material[])olho.materiaisOriginais.Clone();
            materiaisPiscando[olho.materialIndex] = olho.materialPiscando;
            olho.rendererDoOlho.materials = materiaisPiscando;
        }
    }

    private void RestaurarMateriaisOriginais()
    {
        if (olhos == null)
        {
            return;
        }

        foreach (AlvoOlho olho in olhos)
        {
            if (olho == null || olho.rendererDoOlho == null || olho.materiaisOriginais == null)
            {
                continue;
            }

            olho.rendererDoOlho.materials = olho.materiaisOriginais;
        }
    }

    private bool OlhoValido(AlvoOlho olho)
    {
        return olho != null &&
               olho.rendererDoOlho != null &&
               olho.materiaisOriginais != null &&
               olho.materialPiscando != null &&
               olho.materialIndex >= 0 &&
               olho.materialIndex < olho.materiaisOriginais.Length;
    }

    public void FecharOlhos()
    {
        podePiscar = false;
        AplicarPiscada();
    }

    public void AbrirOlhos()
    {
        podePiscar = true;
        RestaurarMateriaisOriginais();
    }
}
