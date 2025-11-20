using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoControlador : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public RawImage telaVideo;
    public RenderTexture renderTexture; // RawImage que exibe o vídeo
    public Canvas canvas;
    public CanvasGroup panelGroup; // arraste o CanvasGroup do painel preto aqui no inspetor
    public float panelFadeDuration = 1f;
    [SerializeField] private GameObject rawImageVideoGO;

    void Awake()
    {
        // Garantir que o painel preto começa invisível e desativado
        panelGroup.alpha = 0f;
        panelGroup.gameObject.SetActive(false);
    }

    public void TocarVideo(string nomeDoVideo)
    {
        // Esconde a tela antes de carregar
        rawImageVideoGO.SetActive(false);

        // Limpa o vídeo anterior
        videoPlayer.Stop();
        videoPlayer.clip = null;

        VideoClip novoClip = Resources.Load<VideoClip>("Videos/" + nomeDoVideo);

        if (novoClip != null)
        {
            videoPlayer.clip = novoClip;
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
        else
        {
            Debug.LogError("Vídeo não encontrado: " + nomeDoVideo);
        }
    }

    public void TocarVideo(VideoClip clip)
    {
        rawImageVideoGO.SetActive(false);

        // Limpa o vídeo anterior
        videoPlayer.Stop();
        videoPlayer.clip = null;

        if (clip != null)
        {
            videoPlayer.clip = clip;
            videoPlayer.Prepare();
            videoPlayer.prepareCompleted += OnVideoPrepared;
        }
        else
        {
            Debug.LogError("Vídeo não encontrado");
        }
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        videoPlayer.prepareCompleted -= OnVideoPrepared;

        StartCoroutine(PrepararEVidear());
    }

    private IEnumerator PrepararEVidear()
    {
        // Inicia o fade-in do painel preto
        yield return StartCoroutine(FadeInPanel());

        // Espera 1 segundo com o fundo preto totalmente opaco
       // yield return new WaitForSeconds(1f);

        // Atribui a textura ao RawImage
        telaVideo.texture = videoPlayer.targetTexture;
        AjustarProporcaoVideo();

        // Mostra o RawImage do vídeo
        rawImageVideoGO.SetActive(true);

        // Começa a tocar o vídeo
        videoPlayer.Play();


        // Inicia o fade-out do painel quando o vídeo terminar
        
        StartCoroutine(EsconderPainelNoFimDoVideo());
    }

    private IEnumerator FadeInPanel()
    {
        panelGroup.alpha = 0f;
        panelGroup.gameObject.SetActive(true);

        float timer = 0f;
        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            panelGroup.alpha = Mathf.Lerp(0, 1, timer / panelFadeDuration);
            yield return null;
        }

        panelGroup.alpha = 1f;
    }

    private IEnumerator EsconderPainelNoFimDoVideo()
    {
        // Espera o vídeo terminar
        while (videoPlayer.isPlaying)
            yield return null;

        // Esconde o vídeo e limpa a textura
        rawImageVideoGO.SetActive(false);
        telaVideo.texture = null;


        //yield return new WaitForSeconds(1f);
        // Fade out no painel preto
        float timer = 0f;
        float startAlpha = panelGroup.alpha;

        while (timer < panelFadeDuration)
        {
            timer += Time.deltaTime;
            panelGroup.alpha = Mathf.Lerp(startAlpha, 0, timer / panelFadeDuration);
            yield return null;
        }

        panelGroup.alpha = 0f;
        panelGroup.gameObject.SetActive(false);

        // Limpa vídeo
        videoPlayer.Stop();
        videoPlayer.clip = null;
    }

    void AjustarProporcaoVideo()
    {
        // Proporção do vídeo original (1440x1080)
        float videoWidth = 1440f;
        float videoHeight = 1080f;
        float videoAspect = videoWidth / videoHeight;

        // Obter a proporção da tela
        float screenWidth = Screen.width;
        float screenHeight = Screen.height;
        float screenAspect = screenWidth / screenHeight;

        // Calcular o fator de escala para o vídeo baseado na tela
        float targetWidth, targetHeight;

        // Se a tela for mais larga do que o vídeo, o vídeo será ajustado pela altura
        if (screenAspect > videoAspect)
        {
            targetHeight = screenHeight;
            targetWidth = targetHeight * videoAspect; // Manter a proporção 4:3
        }
        else
        {
            // Caso contrário, o vídeo será ajustado pela largura
            targetWidth = screenWidth;
            targetHeight = targetWidth / videoAspect; // Manter a proporção 4:3
        }

        // Agora ajustamos as dimensões do RawImage de forma que ele ocupe a tela sem cortar ou esticar
        RectTransform rt = telaVideo.rectTransform;

        // Garantir que o RawImage não ultrapasse os limites do Canvas
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;

        // Ajustar o tamanho sem ultrapassar os limites
        rt.sizeDelta = new Vector2(targetWidth, targetHeight);

        // Verificar se o RawImage ultrapassa os limites da tela (Canvas)
        float canvasWidth = canvas.GetComponent<RectTransform>().rect.width;
        float canvasHeight = canvas.GetComponent<RectTransform>().rect.height;

        // Garantir que o RawImage se ajuste ao Canvas
        if (rt.sizeDelta.x > canvasWidth)
        {
            rt.sizeDelta = new Vector2(canvasWidth, canvasWidth / videoAspect);
        }
        if (rt.sizeDelta.y > canvasHeight)
        {
            rt.sizeDelta = new Vector2(canvasHeight * videoAspect, canvasHeight);
        }
    }

    public void EsconderVideor()
    {
        rawImageVideoGO.SetActive(false); // esconde o vídeo
    }
}
