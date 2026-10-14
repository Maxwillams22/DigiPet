using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicaoDigievolucaoBebe : MonoBehaviour
{
    public Digievolucoes digievolucoes; // Arraste o ScriptableObject
    public Transform slotDeModelo; // Onde o novo modelo sera instanciado
    [SerializeField] private Vector3 escalaModeloNovoNaTransicao = Vector3.one;
    public AudioClip somTransicao;
    public GameObject particulasPrefab; // Prefab com ParticleSystem e textura de fumaca

    private AudioSource audioSource;

    [Header("Fundo Preto 3D")]
    public MeshRenderer fundoRenderer; // o Quad preto
    public MeshRenderer pisoRenderer;
    public CanvasGroup PainelPretoCanvas;
    public float panelFadeDuration = 1f;

    public GameObject botoes;

    private Material fundoMat;
    private Material pisoMat;

    public DigiPet digiPet;
    private bool retornarParaCenaAoFinal;
    private string nomeCenaRetorno;

    void Start()
    {
        fundoMat = fundoRenderer.material;
        pisoMat = pisoRenderer.material;
        fundoMat.color = new Color(0, 0, 0, 0);
        pisoMat.color = new Color(0, 0, 0, 0);
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.clip = somTransicao;
    }

    public void IniciarTransicao(int faseAtual, int faseNova)
    {
        StartCoroutine(FazerTransicao(faseAtual, faseNova));
    }

    public void IniciarTransicao(Digievolucoes novasDigievolucoes, int faseAtual, int faseNova)
    {
        digievolucoes = novasDigievolucoes;
        StartCoroutine(FazerTransicao(faseAtual, faseNova));
    }

    public void ConfigurarRetornoParaCena(string nomeCena)
    {
        nomeCenaRetorno = nomeCena;
        retornarParaCenaAoFinal = !string.IsNullOrWhiteSpace(nomeCena);
    }

    private IEnumerator FazerTransicao(int faseAtual, int faseNova)
    {
        if (digievolucoes == null || digievolucoes.fases == null)
        {
            Debug.LogError("TransicaoDigievolucaoBebe: Digievolucoes nao configurado.");
            yield break;
        }

        if (faseAtual < 0 || faseAtual >= digievolucoes.fases.Length)
        {
            Debug.LogError($"TransicaoDigievolucaoBebe: faseAtual invalida ({faseAtual}).");
            yield break;
        }

        if (faseNova < 0 || faseNova >= digievolucoes.fases.Length)
        {
            Debug.LogError($"TransicaoDigievolucaoBebe: faseNova invalida ({faseNova}).");
            yield break;
        }

        if (botoes != null)
        {
            botoes.gameObject.SetActive(false);
        }

        yield return StartCoroutine(FadeInFundo());

        yield return new WaitForSeconds(1f);
        CameraSeguidoraAdaptativa cameraSeguidora = Camera.main.GetComponent<CameraSeguidoraAdaptativa>();
        if (cameraSeguidora != null)
        {
            cameraSeguidora.AtivarZoomPermanente(1f);
        }

        yield return new WaitForSeconds(3f);

        GameObject modeloAntigo = Instantiate(digievolucoes.fases[faseAtual], slotDeModelo.position, slotDeModelo.rotation, slotDeModelo);
        yield return StartCoroutine(FadeOutPanelPretoCanvas());

        yield return new WaitForSeconds(4f);

        if (particulasPrefab != null)
        {
            if (somTransicao != null)
            {
                audioSource.Play();
            }

            particulasPrefab.SetActive(true);
            var ps = particulasPrefab.GetComponent<ParticleSystem>();
            if (ps != null) ps.Play();
        }

        yield return null;
        if (modeloAntigo != null)
        {
            Destroy(modeloAntigo);
        }

        yield return new WaitForSeconds(0.5f);
        GameObject novoModelo = Instantiate(digievolucoes.fases[faseNova], slotDeModelo.position, slotDeModelo.rotation, slotDeModelo);
        novoModelo.transform.localScale = escalaModeloNovoNaTransicao;
        novoModelo.SetActive(true);

        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(FadeInPanelPretoCanvas());

        novoModelo.SetActive(false);

        if (cameraSeguidora != null)
        {
            cameraSeguidora.DesativarZoomPermanente();
        }

        if (retornarParaCenaAoFinal)
        {
            CenaDigievolucaoBebeState.PrepararFaseAoRetornar(faseNova);
            CenaDigievolucaoBebeState.PrepararFadeAoRetornar();
            SceneManager.LoadScene(nomeCenaRetorno);
            yield break;
        }

        if (digiPet != null)
        {
            digiPet.FinalizarNascimento();
        }

        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(FadeOutFundo());
        Destroy(gameObject);

        if (botoes != null)
        {
            botoes.gameObject.SetActive(true);
        }
    }

    IEnumerator FadeInFundo()
    {
        float tempo = 0f;
        float duracao = 1f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float alpha = tempo / duracao;

            SetAlpha(fundoRenderer, alpha);
            SetAlpha(pisoRenderer, alpha);

            yield return null;
        }
        SetAlpha(fundoRenderer, 1f);
        SetAlpha(pisoRenderer, 1f);
    }

    IEnumerator FadeOutFundo()
    {
        float tempo = 0f;
        float duracao = 1f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            float alpha = 1f - (tempo / duracao);

            SetAlpha(fundoRenderer, alpha);
            SetAlpha(pisoRenderer, alpha);

            yield return null;
        }
        SetAlpha(fundoRenderer, 0f);
        SetAlpha(pisoRenderer, 0f);
    }

    void SetAlpha(MeshRenderer rend, float alpha)
    {
        if (rend != null && rend.material.HasProperty("_Color"))
        {
            Color cor = rend.material.color;
            cor.a = alpha;
            rend.material.color = cor;
        }
    }

    IEnumerator FadeObjeto(GameObject obj, float from, float to, float duration)
    {
        float elapsed = 0;
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        while (elapsed < duration)
        {
            foreach (Renderer rend in renderers)
            {
                foreach (var mat in rend.materials)
                {
                    if (mat.HasProperty("_Color"))
                    {
                        Color col = mat.color;
                        col.a = Mathf.Lerp(from, to, elapsed / duration);
                        mat.color = col;
                    }
                }
            }
            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    void SetAlphaRecursivo(GameObject obj, float alpha)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color col = mat.color;
                    col.a = alpha;
                    mat.color = col;
                    mat.SetFloat("_Mode", 2);
                    mat.EnableKeyword("_ALPHABLEND_ON");
                    mat.renderQueue = 3000;
                }
            }
        }
    }

    private IEnumerator FadeInPanelPretoCanvas()
    {
        PainelPretoCanvas.alpha = 0f;
        PainelPretoCanvas.gameObject.SetActive(true);

        float timer = 0f;
        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            PainelPretoCanvas.alpha = Mathf.Lerp(0, 1, timer / panelFadeDuration);
            yield return null;
        }

        PainelPretoCanvas.alpha = 1f;
        PainelPretoCanvas.gameObject.SetActive(false);
    }

    private IEnumerator FadeOutPanelPretoCanvas()
    {
        PainelPretoCanvas.gameObject.SetActive(true);
        PainelPretoCanvas.alpha = 1f;

        float timer = 0f;
        float startAlpha = PainelPretoCanvas.alpha;

        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            PainelPretoCanvas.alpha = Mathf.Lerp(startAlpha, 0, timer / panelFadeDuration);
            yield return null;
        }

        PainelPretoCanvas.alpha = 0f;
        PainelPretoCanvas.gameObject.SetActive(false);
    }
}
