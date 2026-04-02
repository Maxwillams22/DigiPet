using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;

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

    

    public Light luzPrincipal;

    private GameObject SleepAura;
    private Material materialPiscando;

    [SerializeField] private ChatBubble chatBubbleUI;


    void Start()
    {
        // Calcula posições
        posicaoCentro = Vector2.zero; // Centro da tela (se ancorado ao centro)
        float largura = painelBanheiro.rect.width;
        posicaoInicialForaTela = new Vector2(Screen.width / 2 + largura, 0);

        // Começa fora da tela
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
        FundoBanheiro.SetActive(true);
        FundoDormir.SetActive(false);
        yield return new WaitForSeconds(2f);
        if (somPum != null) audioSource.PlayOneShot(somPum);
        yield return null;
        chatBubbleUI.Parar();
        yield return new WaitForSeconds(3f);
        if (somDescarga != null) audioSource.PlayOneShot(somDescarga);
        yield return new WaitForSeconds(6f);

        FecharPainel();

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
        FundoDormir.SetActive(true);
        FundoBanheiro.SetActive(false);        
        yield return new WaitForSeconds(0.3f);
        if (somNinar != null) audioSource.PlayOneShot(somNinar);
        yield return null;
        chatBubbleUI.Parar();

        digipet.ExecutarAnimacao("sleep");

        Transform pontoSleepAura = EncontrarPontoSleepAura(digipet.modeloAtual.transform);
        SleepAura = Instantiate(particulasSleepAura, pontoSleepAura.position, pontoSleepAura.rotation);
        digipet.modeloAtual.GetComponent<PiscarOlhos>().FecharOlhos();

        yield return new WaitForSeconds(4f);
        luzPrincipal.intensity = 0f;
        FecharPainel();
        yield return new WaitForSeconds(1.5f);

        if (somMusicaDormindo != null)
        {            
            audioSource.resource = somMusicaDormindo;
            audioSource.loop = true; // Ativa o loop
            audioSource.Play();
        }

      //  yield return new WaitForSeconds(6f);
            

    }

    private IEnumerator RotinaAcordar()
    {  

        Destroy(SleepAura);
        yield return new WaitForSeconds(0.5f);
        luzPrincipal.intensity = 2f;
        digipet.modeloAtual.GetComponent<PiscarOlhos>().AbrirOlhos();
        digipet.ExecutarAnimacao("awake");
        audioSource.Stop();
    }

    public void Acordar()
    {      
        StartCoroutine(RotinaAcordar());
    }

    Transform EncontrarPontoSleepAura(Transform origem)
    {
        foreach (Transform t in origem.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "SleepAura") return t;
        }
        return null;
    }
}
