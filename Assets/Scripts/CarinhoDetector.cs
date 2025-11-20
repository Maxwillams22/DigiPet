using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class CarinhoDetector : MonoBehaviour
{
    public DigiPet digiPet;
    public RectTransform imagemDaMao;
    public LayerMask layerBichinho;
    public float distanciaMinima = 50f;
    public int carinhoMaximo = 10;

    private int carinhoAtual = 0;
    private Vector2 toqueAnterior;
    private bool tocandoTela = false;

    private bool esperandoParaMostrarMao = false;
    private float tempoPressionado = 0f;
    public float tempoParaMostrarMao = 0.7f; // 1 segundo

    public List<int> carinhosParaChacoalhar = new List<int> { 40, 80, 120 };

    public AudioSource audioSource;

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) return;
            IniciarToque(Input.mousePosition);
        }
        if (Input.GetMouseButton(0)) VerificarMovimento(Input.mousePosition);
        if (Input.GetMouseButtonUp(0)) EncerrarToque();
#else
    if (Input.touchCount > 0)
    {
        Touch toque = Input.GetTouch(0);

        if (toque.phase == TouchPhase.Began)
        {
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(toque.fingerId)) return;
            IniciarToque(toque.position);
        }
        if (toque.phase == TouchPhase.Moved || toque.phase == TouchPhase.Stationary) VerificarMovimento(toque.position);
        if (toque.phase == TouchPhase.Ended) EncerrarToque();
    }
#endif
    }

    void IniciarToque(Vector2 pos)
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("🛑 Clicou em UI, não mostrar mão!");
            return;
        }

        esperandoParaMostrarMao = true;
        tempoPressionado = 0f;
        toqueAnterior = pos;
        tocandoTela = true;
    }

    void VerificarMovimento(Vector2 pos)
    {
        if (!tocandoTela) return;

        if (esperandoParaMostrarMao)
        {
            tempoPressionado += Time.deltaTime;
            if (tempoPressionado >= tempoParaMostrarMao)
            {
                imagemDaMao.gameObject.SetActive(true);
                AtualizarPosicaoMao(pos);
                esperandoParaMostrarMao = false; // Já mostrou a mão
            }
        }

        AtualizarPosicaoMao(pos);

        if (!imagemDaMao.gameObject.activeSelf) return; // Se a mão ainda não apareceu, para aqui!

        // Daqui para baixo é exatamente o que você já tinha
        Ray raio = Camera.main.ScreenPointToRay(pos);
        if (Physics.Raycast(raio, out RaycastHit hit, 100f, layerBichinho))
        {
            if (hit.transform.IsChildOf(digiPet.modeloAtual.transform))
            {
                float distancia = Vector2.Distance(pos, toqueAnterior);
                if (distancia > distanciaMinima)
                {
                    carinhoAtual++;
                    toqueAnterior = pos;

                    Debug.Log($"🤲 Carinho detectado! Total: {carinhoAtual}");

                    if (carinhosParaChacoalhar.Contains(carinhoAtual))
                    {
                        digiPet.modeloAtual.GetComponent<OvoChacoalhante2>()?.ComecarChacoalhar();
                        audioSource.Play();
                    }


                    if (carinhoAtual >= carinhoMaximo)
                    {

                        digiPet.Digievoluir();
                        //Debug.Log("🐣 Ovo vai chocar!");
                        // imagemDaMao.gameObject.SetActive(false);
                        // enabled = false;
                    }
                }
            }
        }
    }


    void EncerrarToque()
    {
        tocandoTela = false;
        imagemDaMao.gameObject.SetActive(false);
    }

    void AtualizarPosicaoMao(Vector2 pos)
    {
        imagemDaMao.position = pos;
    }
}
