using System.Collections;
using UnityEngine;

public class SequenciaNascimento : MonoBehaviour
{

    public ExplosaoOvo explosaoOvo; // Referência ao script de explosão

    public float amplitude = 10f;
    public float velocidade = 5f;
    public float duracao = 2f; // quanto tempo chacoalha

    private Quaternion rotacaoInicial;
    private bool chacoalhando = false;

    [Header("Modelos do Ovo")]
    public GameObject ovoInteiro;
    public GameObject ovoRachado;
    public GameObject ovoCacos;

    [Header("Efeitos Sonoros")]
    public AudioSource audioSource;
    public AudioClip somRachadura;
    public AudioClip somCacos;

    [Header("Configuração do Bichinho")]
    public Transform slotDoBichinho; // ponto onde o bichinho será instanciado
    private GameObject prefabDoBichinho;
    private GameObject bichinhoInstanciado;

    [Header("Animação do Ovo")]
    public OvoChacoalhante shakeScript; // script que faz o ovo chacoalhar

    [Header("Fundo Preto 3D")]
    public MeshRenderer fundoRenderer; // o Quad preto
    public MeshRenderer pisoRenderer;
    public CanvasGroup PainelPretoCanvas;
    public float panelFadeDuration = 1f;

    public GameObject botoes;

    private Material fundoMat;
    private Material pisoMat;

    void Start()
    {
        // Pega material instanciado do fundo
        fundoMat = fundoRenderer.material;
        pisoMat = pisoRenderer.material;
        fundoMat.color = new Color(0, 0, 0, 0);
        pisoMat.color = new Color(0, 0, 0, 0);
        StartCoroutine(RotinaNascimento());
    }

    public void ConfigurarBichinho(GameObject prefab)
    {
        prefabDoBichinho = prefab;
    }

    private IEnumerator RotinaNascimento()
    {
        botoes.gameObject.SetActive(false);

        // Fade in do fundo preto
        yield return StartCoroutine(FadeInFundo());

        yield return new WaitForSeconds(4f);

        ovoInteiro.SetActive(true);
        yield return StartCoroutine(FadeOutPanelPretoCanvas());         

        // Fade in do ovo inteiro
        SetAlphaRecursivo(ovoInteiro, 0f);
        yield return StartCoroutine(FadeObjeto(ovoInteiro, 0f, 1f, 1f));

        yield return new WaitForSeconds(2f);

        // 2. Primeiro chacoalhar
        ComecarChacoalhar();
        yield return new WaitForSeconds(4f);
    
        // 4. Segundo chacoalhar
        ComecarChacoalhar();
        yield return new WaitForSeconds(4f);

        // 5. Troca para ovo rachado + som
        ovoInteiro.SetActive(false);
        ovoRachado.SetActive(true);
/*
        audioSource.clip = somRachadura;
        audioSource.Play();*/

        if (somRachadura != null) audioSource.PlayOneShot(somRachadura);
        yield return new WaitForSeconds(3f);

        // 6. Troca para ovo cacos + som dos estilhaços
        ovoRachado.SetActive(false);
        ovoCacos.SetActive(true);
        

        // 7. Instancia o bichinho e toca animação
        if (prefabDoBichinho != null && slotDoBichinho != null)
        {
            bichinhoInstanciado = Instantiate(prefabDoBichinho, slotDoBichinho.position, slotDoBichinho.rotation, slotDoBichinho);
            Animator anim = bichinhoInstanciado.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetTrigger("pulo");
                // Ativa a explosão do ovo
                if (explosaoOvo != null)
                {
                    if (somCacos != null) audioSource.PlayOneShot(somCacos);
                    explosaoOvo.Explodir();
                }
            }
        }

        // 8. (Opcional) Espera alguns segundos e destrói a sequência
        yield return new WaitForSeconds(5f);
        yield return StartCoroutine(FadeInPanelPretoCanvas());
        ovoCacos.gameObject.SetActive(false);
        bichinhoInstanciado.gameObject.SetActive(false);
       
        yield return new WaitForSeconds(3f);

        yield return StartCoroutine(FadeOutFundo());
       
        Destroy(gameObject); // Remove o objeto da sequência

        botoes.gameObject.SetActive(true);
    }

    public void ComecarChacoalhar()
    {
        rotacaoInicial = ovoInteiro.transform.localRotation;

        if (!chacoalhando)
            StartCoroutine(Chacoalhar());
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

        // Volta suave à rotação original
        float t = 0f;
        Quaternion rotacaoAtual = ovoInteiro.transform.localRotation;
        while (t < 1f)
        {
            ovoInteiro.transform.localRotation = Quaternion.Slerp(rotacaoAtual, rotacaoInicial, t);
            t += Time.deltaTime * 2f; // velocidade do retorno
            yield return null;
        }

        ovoInteiro.transform.localRotation = rotacaoInicial;
        chacoalhando = false;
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
