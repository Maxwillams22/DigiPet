using DG.Tweening;
using UnityEngine;

public class MenuAcoesUI : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private RectTransform painelMenu;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animacao")]
    [SerializeField] private float duracaoAnimacao = 0.25f;
    [SerializeField] private Vector2 deslocamentoFechado = new Vector2(0f, -60f);
    [SerializeField] private float escalaFechada = 0.7f;
    [SerializeField] private Ease easeAbrir = Ease.OutBack;
    [SerializeField] private Ease easeFechar = Ease.InBack;

    [Header("Comportamento")]
    [SerializeField] private bool iniciarFechado = true;

    private bool aberto;
    private Vector2 posicaoAberta;
    private Vector2 posicaoFechada;
    private Sequence animacaoAtual;

    private void Awake()
    {
        if (painelMenu == null)
        {
            painelMenu = transform as RectTransform;
        }

        if (canvasGroup == null && painelMenu != null)
        {
            canvasGroup = painelMenu.GetComponent<CanvasGroup>();
        }

        if (painelMenu == null || canvasGroup == null)
        {
            Debug.LogWarning("MenuAcoesUI: painelMenu ou canvasGroup nao configurado.");
            enabled = false;
            return;
        }

        posicaoAberta = painelMenu.anchoredPosition;
        posicaoFechada = posicaoAberta + deslocamentoFechado;

        if (iniciarFechado)
        {
            AplicarEstadoFechadoImediato();
        }
        else
        {
            AplicarEstadoAbertoImediato();
        }
    }

    public void AlternarMenu()
    {
        if (aberto)
        {
            FecharMenu();
        }
        else
        {
            AbrirMenu();
        }
    }

    public void AbrirMenu()
    {
        if (aberto) return;

        aberto = true;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;

        TocarAnimacao(
            posicaoAberta,
            Vector3.one,
            1f,
            easeAbrir,
            null
        );
    }

    public void FecharMenu()
    {
        if (!aberto) return;

        aberto = false;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        TocarAnimacao(
            posicaoFechada,
            Vector3.one * escalaFechada,
            0f,
            easeFechar,
            null
        );
    }

    public void FecharMenuImediato()
    {
        animacaoAtual?.Kill();
        AplicarEstadoFechadoImediato();
    }

    private void TocarAnimacao(Vector2 posicaoDestino, Vector3 escalaDestino, float alphaDestino, Ease ease, TweenCallback aoCompletar)
    {
        animacaoAtual?.Kill();

        animacaoAtual = DOTween.Sequence();
        animacaoAtual.Join(painelMenu.DOAnchorPos(posicaoDestino, duracaoAnimacao).SetEase(ease));
        animacaoAtual.Join(painelMenu.DOScale(escalaDestino, duracaoAnimacao).SetEase(ease));
        animacaoAtual.Join(canvasGroup.DOFade(alphaDestino, duracaoAnimacao).SetEase(Ease.OutQuad));

        if (aoCompletar != null)
        {
            animacaoAtual.OnComplete(aoCompletar);
        }
    }

    private void AplicarEstadoFechadoImediato()
    {
        aberto = false;
        painelMenu.anchoredPosition = posicaoFechada;
        painelMenu.localScale = Vector3.one * escalaFechada;
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    private void AplicarEstadoAbertoImediato()
    {
        aberto = true;
        painelMenu.anchoredPosition = posicaoAberta;
        painelMenu.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = true;
        canvasGroup.blocksRaycasts = true;
    }
}
