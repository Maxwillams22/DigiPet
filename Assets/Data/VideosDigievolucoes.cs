using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(fileName = "VideosDigievolucoes", menuName = "DigiPet/Videos Digievoluções")]
public class VideosDigievolucoes : ScriptableObject
{
    [Header("Clipes de vídeo para cada fase (opcional)")]
    public VideoClip[] videosPorFase; // tamanho deve ser 6, pois há 6 evoluções (fase 1 → fase 2, ..., fase 6 → fase 7)

    public VideoClip GetVideoParaFase(int fase)
    {
        if (fase >= 0 && fase < videosPorFase.Length)
        {
            return videosPorFase[fase];
        }

        return null;
    }
}
