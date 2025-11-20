using System.Collections;
using UnityEngine;

public class TransicaoDigievolucaoBebe : MonoBehaviour
{
    public Digievolucoes digievolucoes; // Arraste o ScriptableObject
    public Transform slotDeModelo; // Onde o novo modelo será instanciado
    public AudioClip somTransicao;
    public GameObject particulasPrefab; // Prefab com ParticleSystem e textura de fumaça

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

    void Start()
    {
        // Pega material instanciado do fundo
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

    private IEnumerator FazerTransicao(int faseAtual, int faseNova)
    {

        botoes.gameObject.SetActive(false);

        // Fade in do fundo preto
        yield return StartCoroutine(FadeInFundo());

        yield return new WaitForSeconds(1f);
        CameraSeguidoraAdaptativa cameraSeguidora = Camera.main.GetComponent<CameraSeguidoraAdaptativa>();
        if (cameraSeguidora != null)
        {
            cameraSeguidora.AtivarZoomPermanente(1f);
            //cameraSeguidora.AplicarZoomTemporario(3f, 6f); // Afasta 3 unidades por 2 segundos
        }
        

        yield return new WaitForSeconds(3f);

        // Instancia o modelo da fase atual

        

        GameObject modeloAntigo = Instantiate(digievolucoes.fases[faseAtual], slotDeModelo.position, slotDeModelo.rotation, slotDeModelo);
        yield return StartCoroutine(FadeOutPanelPretoCanvas());

        yield return new WaitForSeconds(4f);

        // Instancia partículas
        if (particulasPrefab != null)
        {
            if (somTransicao != null)
            {
                // Toca o som da digievolução
                audioSource.Play();
            }

            particulasPrefab.SetActive(true);
            var ps = particulasPrefab.GetComponent<ParticleSystem>();
            if (ps != null) ps.Play();

            //cameraSeguidora.IniciarShake(0.1f, 0.3f);
            yield return null;
            Destroy(modeloAntigo);
        }
        yield return null;
        yield return new WaitForSeconds(0.5f);
        GameObject novoModelo = Instantiate(digievolucoes.fases[faseNova], slotDeModelo.position, slotDeModelo.rotation, slotDeModelo);
        
        // Espera o efeito acontecer
        yield return new WaitForSeconds(5f);

        yield return StartCoroutine(FadeInPanelPretoCanvas());
                
        novoModelo.SetActive(false);

        cameraSeguidora.DesativarZoomPermanente();

        digiPet.FinalizarNascimento();

        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(FadeOutFundo());   
        Destroy(gameObject);

        botoes.gameObject.SetActive(true);

    }

    // Ajuda: faz fade em objetos com materiais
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

    // Ajuda: faz fade em objetos com materiais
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
                    mat.SetFloat("_Mode", 2); // transparente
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
        // Fade out no painel preto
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