using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ChatBubble : MonoBehaviour
{
    public Transform alvo; // O Transform da cabeça do personagem
    public Vector3 offset = new Vector3(0.5f, 2f, 0); // Ajuste da posição do balão
    public CanvasGroup canvasGroup;
    public Image iconeStatus;
    public Sprite iconeFome;
    public Sprite iconeBanheiro;

    private Coroutine rotinaExibicao;

    void Awake()
    {
        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f; // Invisível no início
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        // Importante: NÃO desativar o GameObject, só tornar invisível
        gameObject.SetActive(true);
    }

    void Update()
    {
        if (alvo != null)
        {
            //Vector3 posicaoNaTela = Camera.main.WorldToScreenPoint(alvo.position + offset);
            Vector3 posicaoNaTela = Camera.main.WorldToScreenPoint(alvo.position);

            RectTransform canvasRect = GetComponentInParent<Canvas>().GetComponent<RectTransform>();
            RectTransform meuRect = GetComponent<RectTransform>();

            Vector2 localPoint;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, posicaoNaTela, null, out localPoint))
            {
                meuRect.anchoredPosition = localPoint;
            }
        }


    }



    public void MostrarFome()
    {
        MostrarBubble(iconeFome);
    }

    public void MostrarBanheiro()
    {
        MostrarBubble(iconeBanheiro);
    }

    void MostrarBubble(Sprite icone)
    {
        if (rotinaExibicao != null)
            StopCoroutine(rotinaExibicao);

        rotinaExibicao = StartCoroutine(CicloBubble(icone));
    }

    IEnumerator CicloBubble(Sprite icone)
    {
        while (true)
        {
            iconeStatus.sprite = icone;
            canvasGroup.alpha = 1;
            yield return new WaitForSeconds(3f);

            canvasGroup.alpha = 0;
            yield return new WaitForSeconds(1f);
        }
    }

    public void Parar()
    {
        if (rotinaExibicao != null)
            StopCoroutine(rotinaExibicao);

        canvasGroup.alpha = 0;
    }

    public void DefinirAlvo(Transform novoAlvo)
    {
        alvo = novoAlvo;
    }
}
