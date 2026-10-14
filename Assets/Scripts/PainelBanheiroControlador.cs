using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PainelBanheiroControlador : MonoBehaviour
{
    public RectTransform painelBanheiro;
    private Vector2 posicaoInicialForaTela;
    private Vector2 posicaoCentro;

    [Header("Efeitos Sonoros")]
    public AudioSource audioSource;
    public AudioClip somPum;
    public AudioClip somDescarga;
    public AudioClip somNinar;
    public AudioClip somMusicaDormindo;

    public GameObject FundoBanheiro;
    public GameObject FundoDormir;
    public DigiPet digipet;
    public GameObject particulasSleepAura;
    [SerializeField] private GameObject menuAcoes;

    public Light luzPrincipal;

    private GameObject SleepAura;
    private bool menuAcoesEstavaAtivo;

    [SerializeField] private ChatBubble chatBubbleUI;

    void Start()
    {
        posicaoCentro = Vector2.zero;
        float largura = painelBanheiro.rect.width;
        posicaoInicialForaTela = new Vector2(Screen.width / 2 + largura, 0);
        painelBanheiro.anchoredPosition = posicaoInicialForaTela;
    }

    public void AbrirPainel()
    {
        painelBanheiro.DOAnchorPos(posicaoCentro, 0.5f).SetEase(Ease.OutBack);
        StartCoroutine(RotinaUsarBanheiro());
    }

    public void FecharPainel()
    {
        painelBanheiro.DOAnchorPos(posicaoInicialForaTela, 0.5f).SetEase(Ease.InBack);
    }

    private IEnumerator RotinaUsarBanheiro()
    {
        EsconderMenuAcoes();
        FundoBanheiro.SetActive(true);
        FundoDormir.SetActive(false);
        yield return new WaitForSeconds(2f);

        if (somPum != null)
        {
            audioSource.PlayOneShot(somPum);
        }

        yield return null;
        chatBubbleUI.Parar();
        yield return new WaitForSeconds(3f);

        if (somDescarga != null)
        {
            audioSource.PlayOneShot(somDescarga);
        }

        yield return new WaitForSeconds(6f);
        FecharPainel();
        MostrarMenuAcoesSeNecessario();
    }

    public void AbrirPainelBanheiro()
    {
        painelBanheiro.DOAnchorPos(posicaoCentro, 0.5f).SetEase(Ease.OutBack);
        StartCoroutine(RotinaUsarBanheiro());
    }

    public void AbrirPainelDormir()
    {
        painelBanheiro.DOAnchorPos(posicaoCentro, 0.5f).SetEase(Ease.OutBack);
        StartCoroutine(RotinaDormir());
    }

    private IEnumerator RotinaDormir()
    {
        EsconderMenuAcoes();
        FundoDormir.SetActive(true);
        FundoBanheiro.SetActive(false);
        yield return new WaitForSeconds(0.3f);

        if (somNinar != null)
        {
            audioSource.PlayOneShot(somNinar);
        }

        yield return null;
        chatBubbleUI.Parar();

        digipet.ExecutarAnimacao("sleep");

        Transform pontoSleepAura = EncontrarPontoSleepAura(digipet.modeloAtual.transform);
        if (pontoSleepAura != null)
        {
            SleepAura = Instantiate(particulasSleepAura, pontoSleepAura.position, pontoSleepAura.rotation);
            SleepAura.transform.localScale = pontoSleepAura.localScale;
        }

        FecharOlhosDoModeloAtual();

        yield return new WaitForSeconds(4f);
        luzPrincipal.intensity = 0f;
        FecharPainel();
        MostrarMenuAcoesSeNecessario();
        yield return new WaitForSeconds(1.5f);

        if (somMusicaDormindo != null)
        {
            audioSource.resource = somMusicaDormindo;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    private IEnumerator RotinaAcordar()
    {
        if (SleepAura != null)
        {
            Destroy(SleepAura);
        }

        yield return new WaitForSeconds(0.5f);
        luzPrincipal.intensity = 2f;

        AbrirOlhosDoModeloAtual();

        digipet.ExecutarAnimacao("awake");
        audioSource.Stop();
    }

    public void Acordar()
    {
        StartCoroutine(RotinaAcordar());
    }

    private PiscarOlhos EncontrarPiscarOlhos()
    {
        if (digipet == null || digipet.modeloAtual == null)
        {
            return null;
        }

        PiscarOlhos piscarOlhos = digipet.modeloAtual.GetComponent<PiscarOlhos>();
        if (piscarOlhos == null)
        {
            piscarOlhos = digipet.modeloAtual.GetComponentInChildren<PiscarOlhos>(true);
        }

        return piscarOlhos;
    }

    private PiscarOlhos2 EncontrarPiscarOlhos2()
    {
        if (digipet == null || digipet.modeloAtual == null)
        {
            return null;
        }

        PiscarOlhos2 piscarOlhos2 = digipet.modeloAtual.GetComponent<PiscarOlhos2>();
        if (piscarOlhos2 == null)
        {
            piscarOlhos2 = digipet.modeloAtual.GetComponentInChildren<PiscarOlhos2>(true);
        }

        return piscarOlhos2;
    }

    private void FecharOlhosDoModeloAtual()
    {
        PiscarOlhos piscarOlhos = EncontrarPiscarOlhos();
        if (piscarOlhos != null)
        {
            piscarOlhos.FecharOlhos();
            return;
        }

        PiscarOlhos2 piscarOlhos2 = EncontrarPiscarOlhos2();
        if (piscarOlhos2 != null)
        {
            piscarOlhos2.FecharOlhos();
        }
    }

    private void AbrirOlhosDoModeloAtual()
    {
        PiscarOlhos piscarOlhos = EncontrarPiscarOlhos();
        if (piscarOlhos != null)
        {
            piscarOlhos.AbrirOlhos();
            return;
        }

        PiscarOlhos2 piscarOlhos2 = EncontrarPiscarOlhos2();
        if (piscarOlhos2 != null)
        {
            piscarOlhos2.AbrirOlhos();
        }
    }

    Transform EncontrarPontoSleepAura(Transform origem)
    {
        foreach (Transform t in origem.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "SleepAura")
            {
                return t;
            }
        }

        return null;
    }

    private void EsconderMenuAcoes()
    {
        if (menuAcoes == null)
        {
            return;
        }

        menuAcoesEstavaAtivo = menuAcoes.activeSelf;

        MenuAcoesUI menuAcoesUI = menuAcoes.GetComponentInChildren<MenuAcoesUI>(true);
        if (menuAcoesUI != null)
        {
            menuAcoesUI.FecharMenuImediato();
        }

        menuAcoes.SetActive(false);
    }

    private void MostrarMenuAcoesSeNecessario()
    {
        if (menuAcoes != null && menuAcoesEstavaAtivo)
        {
            menuAcoes.SetActive(true);
        }
    }
}
