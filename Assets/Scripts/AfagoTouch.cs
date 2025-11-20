using UnityEngine;
using UnityEngine.UI;

public class AfagoTouch : MonoBehaviour
{
    public Image maoImagem; // Arraste a imagem da mão aqui
    public float tempoVisivel = 0.5f; // Tempo que a mão fica visível

    private float tempoRestante = 0f;

    void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        // Para testes no PC (mouse)
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0))
        {
            Vector2 posicaoTela = Input.mousePosition;
            maoImagem.transform.position = posicaoTela;
            maoImagem.gameObject.SetActive(true);
            tempoRestante = tempoVisivel;
        }
#else
        // Para celulares (toque)
        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0);

            if (toque.phase == TouchPhase.Began || toque.phase == TouchPhase.Moved)
            {
                Vector2 posicaoTela = toque.position;
                maoImagem.transform.position = posicaoTela;
                maoImagem.gameObject.SetActive(true);
                tempoRestante = tempoVisivel;
            }
        }
#endif

        if (tempoRestante > 0)
        {
            tempoRestante -= Time.deltaTime;
            if (tempoRestante <= 0)
            {
                maoImagem.gameObject.SetActive(false);
            }
        }
    }
}
