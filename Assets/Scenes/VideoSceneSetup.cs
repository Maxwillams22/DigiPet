// VideoSceneSetup.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoSceneSetup : MonoBehaviour
{
    public RawImage rawImage;
    public VideoPlayer videoPlayer;
    public RenderTexture renderTexture;
    public Canvas canvas;

    void Start()
    {
        videoPlayer.prepareCompleted += OnVideoPrepared;

        // Load video from Resources/Videos folder
        var clip = Resources.Load<VideoClip>("Videos/koromon-agumon2");
        if (clip != null)
        {
            videoPlayer.clip = clip;
            videoPlayer.Prepare();
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        rawImage.texture = renderTexture;
        AjustarProporcaoVideo();
        videoPlayer.Play();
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
        RectTransform rt = rawImage.rectTransform;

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

        Debug.LogError("canvasWidth " + canvasWidth);
        Debug.LogError("canvasHeight " + canvasHeight);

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


}
