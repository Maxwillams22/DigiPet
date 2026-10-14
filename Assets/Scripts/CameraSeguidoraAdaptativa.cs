using UnityEngine;

public class CameraSeguidoraAdaptativa : MonoBehaviour
{
    public Transform alvo; // Alvo que a câmera seguirá
    public Vector3 offset = new Vector3(0, 2, -6); // Offset base da câmera
    public float suavidadeMovimento = 5f;
    public float margemEscala = 1.5f;

    [Header("Limites de Distância")]
    public float distanciaMinima = 5f;

    private Camera cam;
    private Transform focoPersonalizado = null;
    private ConfiguracaoCameraDigimon configuracaoAtual = null;

    private bool emZoomTemporario = false;
    private bool zoomPermanenteAtivo = false;
    private float tempoZoom = 0f;
    private float duracaoZoom = 2f;
    private float intensidadeZoom = 3f;


    private float intensidadeShake = 0f;
    private float duracaoShake = 0f;
    private float tempoShake = 0f;
    private Vector3 posicaoOriginal;

    void Start()
    {
        cam = Camera.main;

        if (alvo != null)
        {
            focoPersonalizado = EncontrarFocoPersonalizado(alvo);
        }

        posicaoOriginal = transform.localPosition;
    }

    void LateUpdate()
    {
        if (alvo == null) return;

        AtualizarConfiguracaoDoAlvo();

        Vector3 offsetAtual = configuracaoAtual != null ? configuracaoAtual.offset : offset;
        float margemEscalaAtual = configuracaoAtual != null ? configuracaoAtual.margemEscala : margemEscala;
        float distanciaMinimaAtual = configuracaoAtual != null ? configuracaoAtual.distanciaMinima : distanciaMinima;
        float suavidadeMovimentoAtual = configuracaoAtual != null ? configuracaoAtual.suavidadeMovimento : suavidadeMovimento;

        Bounds bounds = ObterBoundingBoxDoModelo();
        float tamanhoModelo = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
        float distanciaAjustada = Mathf.Max(tamanhoModelo * margemEscalaAtual, distanciaMinimaAtual);
        //Vector3 offsetAjustado = offset.normalized * distanciaAjustada;

        float zoomExtra = 0f;
        if (zoomPermanenteAtivo || emZoomTemporario)
        {
            zoomExtra = intensidadeZoom;
        }
        Vector3 offsetAjustado = offsetAtual.normalized * (distanciaAjustada + zoomExtra);

        Transform foco = EncontrarFocoCamera(alvo);
        Vector3 pontoDeEnquadramento = foco != null ? foco.position : bounds.center;

        // Calcula posição da câmera com base no ponto real de enquadramento.
        // Usar o root do prefab deixa a câmera baixa demais em Digimons altos.
        Vector3 destino = pontoDeEnquadramento + offsetAjustado;
        transform.position = Vector3.Lerp(transform.position, destino, Time.deltaTime * suavidadeMovimentoAtual);
        transform.LookAt(pontoDeEnquadramento);

        if (emZoomTemporario)
        {
            tempoZoom += Time.deltaTime;
            if (tempoZoom >= duracaoZoom)
            {
                emZoomTemporario = false;
            }
        }

        if (duracaoShake > 0)
        {
            tempoShake += Time.deltaTime;
            if (tempoShake < duracaoShake)
            {
                Vector3 shake = Random.insideUnitSphere * intensidadeShake;
                transform.localPosition += shake;
            }
            else
            {
                transform.localPosition = posicaoOriginal;
                duracaoShake = 0f;
                tempoShake = 0f;
            }
        }

    }

    private void AtualizarConfiguracaoDoAlvo()
    {
        configuracaoAtual = alvo.GetComponentInChildren<ConfiguracaoCameraDigimon>(true);
    }

    Transform EncontrarFocoCamera(Transform origem)
    {
        foreach (Transform t in origem.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "FocoCamera") return t;
        }
        return null;
    }

    Bounds ObterBoundingBoxDoModelo()
    {
        if (alvo == null) return new Bounds(alvo.position, Vector3.one);

        Renderer[] renderers = alvo.GetComponentsInChildren<Renderer>();
        Bounds bounds = new Bounds(alvo.position, Vector3.zero);

        foreach (Renderer rend in renderers)
        {
            bounds.Encapsulate(rend.bounds);
        }

        return bounds;
    }

    Transform EncontrarFocoPersonalizado(Transform raiz)
    {
        Transform foco = raiz.Find("FocoCamera");
        return foco;
    }

    void OnDrawGizmos()
    {
        if (alvo != null)
        {
            Transform foco = EncontrarFocoCamera(alvo);
            if (foco != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawSphere(foco.position, 0.2f);
            }
        }
    }

    public void AplicarZoomTemporario(float intensidade, float duracao)
    {
        intensidadeZoom = intensidade;
        duracaoZoom = duracao;
        tempoZoom = 0f;
        emZoomTemporario = true;
    }

    // Zoom permanente (liga/desliga)
    public void AtivarZoomPermanente(float intensidade)
    {
        intensidadeZoom = intensidade;
        zoomPermanenteAtivo = true;
    }

    public void DesativarZoomPermanente()
    {
        zoomPermanenteAtivo = false;
    }

    public void IniciarShake(float intensidade, float duracao)
    {
        intensidadeShake = intensidade;
        duracaoShake = duracao;
        tempoShake = 0f;
    }

}
