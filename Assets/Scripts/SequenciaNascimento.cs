using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SequenciaNascimento : MonoBehaviour
{
    [Header("Materiais do Ovo")]
    [SerializeField] private Renderer[] renderersOvoInteiroCascaExterna;
    [SerializeField] private Renderer[] renderersOvoRachadoCascaExterna;
    [SerializeField] private Transform raizCacosQuebrados;
    [SerializeField] private Renderer esferaOvoQuebradoRenderer;
    [SerializeField] private int materialIndexCascaExterna = 0;

    private Material materialDoOvo;

    public ExplosaoOvo explosaoOvo;

    public float amplitude = 10f;
    public float velocidade = 5f;
    public float duracao = 2f;

    private Quaternion rotacaoInicial;
    private bool chacoalhando;

    [Header("Modelos do Ovo")]
    public GameObject ovoInteiro;
    public GameObject ovoRachado;
    public GameObject ovoCacos;

    [Header("Efeitos Sonoros")]
    public AudioSource audioSource;
    public AudioClip somRachadura;
    public AudioClip somCacos;

    [Header("Configuracao do Bichinho")]
    public Transform slotDoBichinho;
    private GameObject prefabDoBichinho;
    private GameObject bichinhoInstanciado;

    [Header("Animacao do Ovo")]
    public OvoChacoalhante shakeScript;

    [Header("Fundo Preto 3D")]
    public MeshRenderer fundoRenderer;
    public MeshRenderer pisoRenderer;
    public CanvasGroup PainelPretoCanvas;
    public float panelFadeDuration = 1f;
    [SerializeField] private float esperaComTelaPretaAntesDeRevelar = 0.15f;
    [SerializeField] private float esperaComTelaPretaAntesDeVoltar = 0.15f;

    public GameObject botoes;

    private Material fundoMat;
    private Material pisoMat;
    private bool retornarParaCenaAoFinal;
    private string nomeCenaRetorno;

    void Start()
    {
        fundoMat = fundoRenderer.material;
        pisoMat = pisoRenderer.material;
        fundoMat.color = new Color(0, 0, 0, 0);
        pisoMat.color = new Color(0, 0, 0, 0);

        AplicarMaterialDoOvo();
        StartCoroutine(RotinaNascimento());
    }

    public void ConfigurarBichinho(GameObject prefab)
    {
        prefabDoBichinho = prefab;
    }

    public void ConfigurarMaterialDoOvo(Material material)
    {
        materialDoOvo = material;
        AplicarMaterialDoOvo();
    }

    public void ConfigurarRetornoParaCena(string nomeCena)
    {
        nomeCenaRetorno = nomeCena;
        retornarParaCenaAoFinal = !string.IsNullOrWhiteSpace(nomeCena);
    }

    private void AplicarMaterialDoOvo()
    {
        if (materialDoOvo == null)
        {
            return;
        }

        AplicarMateriaisNosRenderers(renderersOvoInteiroCascaExterna, materialDoOvo, "ovo inteiro");
        AplicarMateriaisNosRenderers(renderersOvoRachadoCascaExterna, materialDoOvo, "ovo rachado externo");
        AplicarMaterialNosCacos(raizCacosQuebrados, materialDoOvo);
        AplicarMaterialEmIndice(esferaOvoQuebradoRenderer, materialIndexCascaExterna, materialDoOvo, "esfera do ovo quebrado");
    }

    private void AplicarMateriaisNosRenderers(Renderer[] renderers, Material material, string debugLabel)
    {
        if (renderers == null || renderers.Length == 0)
        {
            Debug.LogWarning($"SequenciaNascimento: nenhum renderer configurado para {debugLabel}.");
            return;
        }

        for (int i = 0; i < renderers.Length; i++)
        {
            AplicarMaterialEmIndice(renderers[i], materialIndexCascaExterna, material, $"{debugLabel} [{i}]");
        }
    }

    private void AplicarMaterialNosCacos(Transform root, Material material)
    {
        if (root == null || material == null)
        {
            Debug.LogWarning("SequenciaNascimento: raiz dos cacos nao configurada ou material do ovo ausente.");
            return;
        }

        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            Debug.LogWarning("SequenciaNascimento: nenhum Renderer encontrado na raiz dos cacos.");
        }

        foreach (Renderer currentRenderer in renderers)
        {
            AplicarMaterialEmIndice(currentRenderer, materialIndexCascaExterna, material, currentRenderer.name);
            }
    }

    private void AplicarMaterialEmIndice(Renderer rendererTarget, int materialIndex, Material material, string debugLabel)
    {
        if (rendererTarget == null || material == null)
        {
            Debug.LogWarning($"SequenciaNascimento: renderer nao configurado para {debugLabel}.");
            return;
        }

        Material[] materials = rendererTarget.materials;
        if (materialIndex < 0 || materialIndex >= materials.Length)
        {
            Debug.LogWarning($"SequenciaNascimento: indice de material invalido em {debugLabel}. Indice atual: {materialIndex}, materiais disponiveis: {materials.Length}.");
            return;
        }

        materials[materialIndex] = material;
        rendererTarget.materials = materials;
    }

    private IEnumerator RotinaNascimento()
    {
        if (botoes != null)
        {
            botoes.gameObject.SetActive(false);
        }

        // Espera um frame para permitir que o controlador da cena dedicada
        // injete as configuracoes antes da sequencia comecar.
        yield return null;

        if (retornarParaCenaAoFinal)
        {
            PrepararEntradaDaCenaDedicada();
            ovoInteiro.SetActive(true);
            yield return StartCoroutine(RevelarOvoNaCenaDedicada());
        }
        else
        {
            yield return StartCoroutine(FadeInFundo());
            yield return new WaitForSeconds(4f);

            ovoInteiro.SetActive(true);
            yield return StartCoroutine(FadeOutPanelPretoCanvas());

            SetAlphaRecursivo(ovoInteiro, 0f);
            yield return StartCoroutine(FadeObjeto(ovoInteiro, 0f, 1f, 1f));
        }

        yield return new WaitForSeconds(2f);

        ComecarChacoalhar();
        yield return new WaitForSeconds(4f);

        ComecarChacoalhar();
        yield return new WaitForSeconds(4f);

        ovoInteiro.SetActive(false);
        ovoRachado.SetActive(true);

        if (somRachadura != null)
        {
            audioSource.PlayOneShot(somRachadura);
        }
        yield return new WaitForSeconds(3f);

        ovoRachado.SetActive(false);
        ovoCacos.SetActive(true);

        if (prefabDoBichinho != null && slotDoBichinho != null)
        {
            bichinhoInstanciado = Instantiate(prefabDoBichinho, slotDoBichinho.position, slotDoBichinho.rotation, slotDoBichinho);
            Animator anim = bichinhoInstanciado.GetComponent<Animator>();
            if (anim == null)
            {
                anim = bichinhoInstanciado.GetComponentInChildren<Animator>(true);
            }

            if (anim != null)
            {
                anim.SetTrigger("pulo");
            }

            if (explosaoOvo != null)
            {
                if (somCacos != null)
                {
                    audioSource.PlayOneShot(somCacos);
                }

                explosaoOvo.Explodir();
            }
        }

        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(FadeInPanelPretoCanvas());
        ovoCacos.gameObject.SetActive(false);

        if (bichinhoInstanciado != null)
        {
            bichinhoInstanciado.gameObject.SetActive(false);
        }

        yield return new WaitForSeconds(3f);

        if (retornarParaCenaAoFinal)
        {
            CenaNascimentoState.PrepararFaseAoRetornar(1);
            CenaNascimentoState.PrepararFadeAoRetornar();
            if (esperaComTelaPretaAntesDeVoltar > 0f)
            {
                yield return new WaitForSeconds(esperaComTelaPretaAntesDeVoltar);
            }
            SceneManager.LoadScene(nomeCenaRetorno);
            yield break;
        }

        yield return StartCoroutine(FadeOutFundo());

        Destroy(gameObject);

        if (botoes != null)
        {
            botoes.gameObject.SetActive(true);
        }
    }

    public void ComecarChacoalhar()
    {
        rotacaoInicial = ovoInteiro.transform.localRotation;

        if (!chacoalhando)
        {
            StartCoroutine(Chacoalhar());
        }
    }

    private IEnumerator Chacoalhar()
    {
        chacoalhando = true;

        float tempo = 0f;

        while (tempo < duracao)
        {
            float angulo = Mathf.Sin(Time.time * velocidade) * amplitude;
            ovoInteiro.transform.localRotation = rotacaoInicial * Quaternion.Euler(0, angulo, 0);
            tempo += Time.deltaTime;
            yield return null;
        }

        float t = 0f;
        Quaternion rotacaoAtual = ovoInteiro.transform.localRotation;
        while (t < 1f)
        {
            ovoInteiro.transform.localRotation = Quaternion.Slerp(rotacaoAtual, rotacaoInicial, t);
            t += Time.deltaTime * 2f;
            yield return null;
        }

        ovoInteiro.transform.localRotation = rotacaoInicial;
        chacoalhando = false;
    }

    IEnumerator FadeInFundo()
    {
        float tempo = 0f;
        float duracaoFade = 1f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            float alpha = tempo / duracaoFade;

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
        float duracaoFade = 1f;

        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;
            float alpha = 1f - (tempo / duracaoFade);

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
        float elapsed = 0f;
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        while (elapsed < duration)
        {
            foreach (Renderer rend in renderers)
            {
                foreach (Material mat in rend.materials)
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
                    mat.SetFloat("_Mode", 2f);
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
            PainelPretoCanvas.alpha = Mathf.Lerp(0f, 1f, timer / panelFadeDuration);
            yield return null;
        }

        PainelPretoCanvas.alpha = 1f;
    }

    private IEnumerator FadeOutPanelPretoCanvas()
    {
        PainelPretoCanvas.gameObject.SetActive(true);
        PainelPretoCanvas.alpha = 1f;

        if (esperaComTelaPretaAntesDeRevelar > 0f)
        {
            yield return new WaitForSeconds(esperaComTelaPretaAntesDeRevelar);
        }

        float timer = 0f;
        float startAlpha = PainelPretoCanvas.alpha;

        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            PainelPretoCanvas.alpha = Mathf.Lerp(startAlpha, 0f, timer / panelFadeDuration);
            yield return null;
        }

        PainelPretoCanvas.alpha = 0f;
        PainelPretoCanvas.gameObject.SetActive(false);
    }

    private void PrepararEntradaDaCenaDedicada()
    {
        SetAlpha(fundoRenderer, 1f);
        SetAlpha(pisoRenderer, 1f);

        if (PainelPretoCanvas != null)
        {
            PainelPretoCanvas.gameObject.SetActive(true);
            PainelPretoCanvas.alpha = 1f;
        }
    }

    private IEnumerator RevelarOvoNaCenaDedicada()
    {
        SetAlphaRecursivo(ovoInteiro, 0f);

        if (PainelPretoCanvas != null && esperaComTelaPretaAntesDeRevelar > 0f)
        {
            yield return new WaitForSeconds(esperaComTelaPretaAntesDeRevelar);
        }

        float timer = 0f;
        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / panelFadeDuration);

            if (PainelPretoCanvas != null)
            {
                PainelPretoCanvas.alpha = Mathf.Lerp(1f, 0f, t);
            }

            DefinirAlphaDoObjeto(ovoInteiro, Mathf.Lerp(0f, 1f, t));
            yield return null;
        }

        if (PainelPretoCanvas != null)
        {
            PainelPretoCanvas.alpha = 0f;
            PainelPretoCanvas.gameObject.SetActive(false);
        }

        DefinirAlphaDoObjeto(ovoInteiro, 1f);
    }

    private void DefinirAlphaDoObjeto(GameObject obj, float alpha)
    {
        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color col = mat.color;
                    col.a = alpha;
                    mat.color = col;
                }
            }
        }
    }
}
