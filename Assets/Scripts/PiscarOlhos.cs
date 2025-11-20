using System.Collections;
using UnityEngine;

public class PiscarOlhos : MonoBehaviour
{
    public Renderer rendererDoPersonagem;
    public int materialIndex = 0;
    public Material materialNormal;
    public Material materialPiscando;

    public float duracaoPiscada = 0.1f;

    private Material[] materiaisOriginais;
    private Coroutine rotinaPiscando;
    private bool podePiscar = true;

    private void Start()
    {
        if (rendererDoPersonagem != null)
        {
            materiaisOriginais = rendererDoPersonagem.materials;
        }

        rotinaPiscando = StartCoroutine(Piscar());
    }

    private IEnumerator Piscar()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(3f, 5f));

            if (podePiscar && rendererDoPersonagem != null && materialIndex < materiaisOriginais.Length)
            {
                Material[] materiaisPiscando = (Material[])materiaisOriginais.Clone();
                materiaisPiscando[materialIndex] = materialPiscando;
                rendererDoPersonagem.materials = materiaisPiscando;

                yield return new WaitForSeconds(duracaoPiscada);

                rendererDoPersonagem.materials = materiaisOriginais;
            }
        }
    }

    public void FecharOlhos()
    {
        podePiscar = false;

        if (rendererDoPersonagem != null && materialIndex < materiaisOriginais.Length)
        {
            Material[] materiaisFechados = (Material[])materiaisOriginais.Clone();
            materiaisFechados[materialIndex] = materialPiscando;
            rendererDoPersonagem.materials = materiaisFechados;
        }
    }

    public void AbrirOlhos()
    {
        podePiscar = true;

        if (rendererDoPersonagem != null)
        {
            rendererDoPersonagem.materials = materiaisOriginais;
        }
    }
}
