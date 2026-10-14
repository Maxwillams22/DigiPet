using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class DigiPet : MonoBehaviour
{
    public Transform slotDeModelo;
    [Header("Fallback local")]
    public Digievolucoes digimonAtual; // Aqui você arrasta o ScriptableObject no Inspector
    [SerializeField] private DigimonDefinition[] digimonDefinitionsCatalog;
    public GameObject modeloAtual;
    private const string CHAVE_FASE = "faseAtual";
    private int faseAtual;
    public VideoControlador videoControlador;
    public VideosDigievolucoes videoDigievolucoes;
    public GameObject prefabAlimento; // Arraste no Inspector
    private GameObject alimentoInstanciado;
    public GameObject ilha;
    public GameObject principio;
    public GameObject sequenciaNascimentoPrefab; // Prefab com o script SequenciaNascimento já configurado
    public Transform localNascimento;

    [Header("Transicao da Cena de Nascimento")]
    [SerializeField] private bool usarCenaDedicadaParaNascimento = true;
    [SerializeField] private string nomeCenaNascimento = "Nascimento";
    [SerializeField] private float duracaoFadeParaCenaNascimento = 1f;
    [SerializeField] private float esperaComTelaPretaAntesDaCenaNascimento = 1f;
    [SerializeField] private float duracaoFadeAoVoltarDaCenaNascimento = 1f;
    [SerializeField] private float esperaComTelaPretaAoVoltarDaCenaNascimento = 0.15f;

    public CanvasGroup painelPreto;
    public GameObject botoes;

    [Header("Digievolucao Bebe > Treinamento")]
    public GameObject TransicaoDigievolucaoBebePrefab;
    [SerializeField] private bool usarCenaDedicadaParaDigievolucaoBebe = true;
    [SerializeField] private string nomeCenaDigievolucaoBebe = "DigievolucaoBebe";
    private bool estaComendo = false;

    [SerializeField] private ChatBubble chatBubbleUI;
    private DigimonProgressData progressoAtual;
    private DigimonDefinition selectedDefinition;
    private bool transicaoNascimentoEmAndamento;
    void Start()
    {
        AplicarDigimonSelecionadoSeExistir();
        TentarCarregarSessaoDoSaveQuandoUnica();

        int? faseForcadaAoRetornar = CenaDigievolucaoBebeState.ConsumirFaseAoRetornar() ?? CenaNascimentoState.ConsumirFaseAoRetornar();
        int faseSalva = faseForcadaAoRetornar ?? ObterFaseInicial();
        videoControlador.EsconderVideor();
        ilha.SetActive(false);
        principio.SetActive(false);

        ExibirBotoes(faseSalva);
        InicializarFase(faseSalva);
        if (faseForcadaAoRetornar.HasValue)
        {
            SalvarFaseAtual();
        }
        AplicarFadeDeRetornoSeNecessario();

    }

    private void AplicarDigimonSelecionadoSeExistir()
    {
        if (!DigimonSelectionState.HasSelection)
        {
            return;
        }

        DigimonDefinition selected = DigimonSelectionState.SelectedDigimon;
        if (selected == null)
        {
            return;
        }

        selectedDefinition = selected;

        if (selected.digievolucoes != null)
        {
            digimonAtual = selected.digievolucoes;
        }

        if (selected.videosDigievolucoes != null)
        {
            videoDigievolucoes = selected.videosDigievolucoes;
        }

        if (CurrentDigimonSession.HasProgress)
        {
            progressoAtual = CurrentDigimonSession.SelectedProgress;
        }
    }

    private void TentarCarregarSessaoDoSaveQuandoUnica()
    {
        if (selectedDefinition != null && progressoAtual != null)
        {
            return;
        }

        PlayerSaveData save = SaveSystem.Load();
        if (save == null || save.activeDigimons == null)
        {
            return;
        }

        List<DigimonProgressData> ativos = save.activeDigimons
            .Where(progress => progress != null && progress.lifecycleState == DigimonLifecycleState.Active)
            .ToList();

        if (ativos.Count != 1)
        {
            return;
        }

        DigimonProgressData progressoUnico = ativos[0];
        DigimonDefinition definition = EncontrarDigimonDefinitionPorId(progressoUnico.digimonId);
        if (definition == null)
        {
            Debug.LogWarning($"DigiPet: nao foi possivel localizar DigimonDefinition para o digimonId '{progressoUnico.digimonId}'.");
            return;
        }

        selectedDefinition = definition;
        progressoAtual = progressoUnico;

        if (definition.digievolucoes != null)
        {
            digimonAtual = definition.digievolucoes;
        }

        if (definition.videosDigievolucoes != null)
        {
            videoDigievolucoes = definition.videosDigievolucoes;
        }

        CurrentDigimonSession.Set(definition, progressoUnico);
        DigimonSelectionState.SetSelection(definition);
    }

    private DigimonDefinition EncontrarDigimonDefinitionPorId(string digimonId)
    {
        if (string.IsNullOrWhiteSpace(digimonId) || digimonDefinitionsCatalog == null)
        {
            return null;
        }

        foreach (DigimonDefinition definition in digimonDefinitionsCatalog)
        {
            if (definition == null)
            {
                continue;
            }

            string definitionId = !string.IsNullOrWhiteSpace(definition.id)
                ? definition.id
                : definition.displayName;

            if (definitionId == digimonId)
            {
                return definition;
            }
        }

        return null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void comer()
    {

        Debug.Log("estaComendo: " + estaComendo);

        if (!estaComendo)
        {
            estaComendo = true;
            StartCoroutine(SimularMordidas());


            // Recupera o valor atual de comida, ou 0 se não existir
            int comida = ObterComidaAtual();

            // Soma 10
            comida += 10;

            // Salva o novo valor
            SalvarComidaAtual(comida);

            Debug.Log("Ja comeu: " + comida);

            // Se chegou a 100 ou mais, executa a ação
            if (comida >= 100)
            {
                // Aqui você coloca a ação que deseja (ex: evoluir o bichinho)
                Debug.Log("O bichinho está pronto para evoluir!");
                //anim.SetTrigger("walk");
                SalvarComidaAtual(0);

                chatBubbleUI.MostrarBanheiro();
            }
        }
          
    }

    Transform EncontrarPontoAlimento(Transform origem)
    {
        foreach (Transform t in origem.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == "PontoAlimento") return t;
        }
        return null;
    }

    private IEnumerator SimularMordidas()
    {
        
        Animator anim = modeloAtual.GetComponent<Animator>();
        if (anim == null)
        {
            anim = modeloAtual.GetComponentInChildren<Animator>(true);
        }

        if (anim != null)
        {
            anim.SetTrigger("eat");
        }

        Transform pontoAlimento = EncontrarPontoAlimento(modeloAtual.transform);

        if (pontoAlimento != null && prefabAlimento != null)
        {
            // Destroi todos os alimentos antigos
            foreach (Transform child in pontoAlimento)
            {
                if (child.name == "AlimentoInstanciado")
                    Destroy(child.gameObject);
            }

            alimentoInstanciado = Instantiate(prefabAlimento, pontoAlimento.position, pontoAlimento.rotation, pontoAlimento);
            alimentoInstanciado.name = "AlimentoInstanciado";
            alimentoInstanciado.transform.localScale = Vector3.one * 0.03f;
        }

        yield return new WaitForSeconds(0.5f); // Espera a mão chegar perto da boca

        if (alimentoInstanciado != null)
            Destroy(alimentoInstanciado);

        yield return new WaitForSeconds(2f);

        estaComendo = false;
    }


    public void andar()
    {
      //  Animator animAdulto = agumon.GetComponent<Animator>();
       // animAdulto.SetTrigger("walk");
    }

    public void ExibirBotoes(int fase)
    {
        if (fase > 0)
        {
            botoes.SetActive(true);
        }
        else
        {
            botoes.SetActive(false);
        }
    }
    public void InicializarFase(int fase)
    {
        if(fase > 0)
        {           
            ilha.SetActive(true);
            principio.SetActive(false);
        } else
        {
            botoes.SetActive(false);
            ilha.SetActive(false);
            principio.SetActive(true);
        }


        if (modeloAtual != null)
            Destroy(modeloAtual);

        if (fase >= 0 && fase < digimonAtual.fases.Length)
        {
            modeloAtual = Instantiate(digimonAtual.fases[fase], slotDeModelo.position, slotDeModelo.rotation, slotDeModelo);
            faseAtual = fase;

            if (fase == 0)
            {
                AplicarMaterialDoOvoNoModeloAtual();
            }

            Transform pontoChat = EncontrarTransformRecursivo(modeloAtual.transform, "PontoChatBubble");
            if (pontoChat != null && chatBubbleUI != null)
            {
                chatBubbleUI.DefinirAlvo(pontoChat);
            }

            // ✅ Verifica se o modelo tem um FocoCamera
            Transform focoExistente = EncontrarTransformRecursivo(modeloAtual.transform, "FocoCamera");
            Debug.LogWarning("focoExistente. " + focoExistente);
            if (focoExistente == null)
            {
                // Cria automaticamente um FocoCamera centralizado no modelo
                GameObject focoCamera = new GameObject("FocoCamera");
                focoCamera.transform.SetParent(modeloAtual.transform);

                Bounds bounds = ObterBoundsDoModelo(modeloAtual);

                // Corrigir posição do foco baseado no centro do modelo
                Vector3 centroGlobal = bounds.center;
                Vector3 centroLocal = modeloAtual.transform.InverseTransformPoint(centroGlobal);

                focoCamera.transform.localPosition = centroLocal;
            }
        }
        else
        {
            Debug.LogWarning("Fase inválida.");
        }
    }

    private Transform EncontrarTransformRecursivo(Transform raiz, string nome)
    {
        foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == nome)
            {
                return t;
            }
        }

        return null;
    }

    private void AplicarMaterialDoOvoNoModeloAtual()
    {
        if (modeloAtual == null || selectedDefinition == null || selectedDefinition.eggMaterial == null)
        {
            return;
        }

        Renderer[] renderers = modeloAtual.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer rendererAtual in renderers)
        {
            Material[] materials = rendererAtual.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = selectedDefinition.eggMaterial;
            }

            rendererAtual.materials = materials;
        }
    }


    public void Digievoluir()
    {
        chatBubbleUI.Parar();

        int proximaFase = faseAtual + 1;
        if (proximaFase < digimonAtual.fases.Length)
        {

            if (proximaFase == 1)
            {
                IniciarNascimento();

            } else if(proximaFase == 2){

                IniciarDigievolucaoBebe();

            } else {

                VideoClip video = videoDigievolucoes.GetVideoParaFase(faseAtual);
                if (video != null)
                {
                    videoControlador.TocarVideo(video); // usa a nova sobrecarga
                }

                StartCoroutine(DigievoluirDepoisDeDelay(proximaFase));
            }

            
        }
        else
        {
            Debug.Log("Bicho já está na última fase.");
        }
    }
    private IEnumerator DigievoluirDepoisDeDelay(int novaFase)
    {
        yield return new WaitForSeconds(2f); // espera 2 segundos

        InicializarFase(novaFase);
        SalvarFaseAtual();
    }

    public void Regredir()
    {
        int faseAnterior = faseAtual - 1;
        if (faseAnterior < digimonAtual.fases.Length && faseAnterior >= 0)
        {
            InicializarFase(faseAnterior);
            SalvarFaseAtual();
        }
        else
        {
            Debug.Log("Bicho já está na última fase.");
        }
    }

    public void SalvarFaseAtual()
    {
        if (progressoAtual != null)
        {
            progressoAtual.faseAtual = faseAtual;
            PersistirProgressoAtual();
            return;
        }

        PlayerPrefs.SetInt(CHAVE_FASE, faseAtual);
        PlayerPrefs.Save();
    }

    private int ObterFaseInicial()
    {
        if (progressoAtual != null)
        {
            return progressoAtual.faseAtual;
        }

        return PlayerPrefs.GetInt(CHAVE_FASE, 0);
    }

    private int ObterComidaAtual()
    {
        if (progressoAtual != null)
        {
            return progressoAtual.stats.comida;
        }

        return PlayerPrefs.GetInt("comida", 0);
    }

    private void SalvarComidaAtual(int comida)
    {
        if (progressoAtual != null)
        {
            progressoAtual.stats.comida = comida;
            PersistirProgressoAtual();
            return;
        }

        PlayerPrefs.SetInt("comida", comida);
        PlayerPrefs.Save();
    }

    private void PersistirProgressoAtual()
    {
        if (progressoAtual == null)
        {
            return;
        }

        SaveSystem.TouchProgress(progressoAtual);
        PlayerSaveData save = SaveSystem.Load();
        SaveSystem.UpsertProgress(save, progressoAtual);
        SaveSystem.Save(save);
        CurrentDigimonSession.Set(CurrentDigimonSession.SelectedDefinition, progressoAtual);
    }

    private Bounds ObterBoundsDoModelo(GameObject modelo)
    {
        Renderer[] renderers = modelo.GetComponentsInChildren<Renderer>();
        Bounds bounds = new Bounds(modelo.transform.position, Vector3.zero);

        foreach (Renderer rend in renderers)
        {
            bounds.Encapsulate(rend.bounds);
        }

        return bounds;
    }

    public void IniciarNascimento()
    {
        if (transicaoNascimentoEmAndamento)
        {
            return;
        }

        if (usarCenaDedicadaParaNascimento)
        {
            StartCoroutine(RotinaIrParaCenaNascimento());
            return;
        }

        // Esconde o modelo atual, se houver (ex: o ovo inicial da fase 0)
        if (modeloAtual != null)
            modeloAtual.SetActive(false);

        // Instancia o prefab da sequência de nascimento
        GameObject sequencia = Instantiate(sequenciaNascimentoPrefab, localNascimento.position, localNascimento.rotation);

        // Passa o modelo da próxima fase (o bichinho) para o script SequenciaNascimento
        SequenciaNascimento seqScript = sequencia.GetComponent<SequenciaNascimento>();
        seqScript.ConfigurarBichinho(digimonAtual.fases[1]); // fase 1, que é o bichinho que nasce
        seqScript.PainelPretoCanvas = painelPreto;
        seqScript.botoes = botoes;
        seqScript.ConfigurarMaterialDoOvo(selectedDefinition != null ? selectedDefinition.eggMaterial : null);

        // Salva a nova fase para garantir persistência
        faseAtual = 1;
        StartCoroutine(DigievoluirDepoisDeDelay(faseAtual));
    }

    private IEnumerator RotinaIrParaCenaNascimento()
    {
        transicaoNascimentoEmAndamento = true;

        if (botoes != null)
        {
            botoes.SetActive(false);
        }

        if (painelPreto != null)
        {
            yield return StartCoroutine(FadeInPainelPreto(duracaoFadeParaCenaNascimento));
        }

        if (modeloAtual != null)
        {
            modeloAtual.SetActive(false);
        }

        if (esperaComTelaPretaAntesDaCenaNascimento > 0f)
        {
            yield return new WaitForSeconds(esperaComTelaPretaAntesDaCenaNascimento);
        }

        CenaNascimentoState.ConfigurarNascimento(
            digimonAtual.fases[1],
            selectedDefinition != null ? selectedDefinition.eggMaterial : null,
            SceneManager.GetActiveScene().name
        );

        SceneManager.LoadScene(nomeCenaNascimento);
    }

    public void FinalizarNascimento()
    {
        InicializarFase(faseAtual);
        SalvarFaseAtual();
    }

    public void IniciarDigievolucaoBebe()
    {
        if (usarCenaDedicadaParaDigievolucaoBebe)
        {
            StartCoroutine(RotinaIrParaCenaDigievolucaoBebe());
            return;
        }

        // Esconde o modelo atual, se houver (ex: o ovo inicial da fase 0)
        if (modeloAtual != null)
            modeloAtual.SetActive(false);
        // Instancia o prefab da sequência de nascimento
        GameObject transicao = Instantiate(TransicaoDigievolucaoBebePrefab, localNascimento.position, localNascimento.rotation);
        TransicaoDigievolucaoBebe transScript = transicao.GetComponent<TransicaoDigievolucaoBebe>();
        if (transScript != null)
        {
            transScript.PainelPretoCanvas = painelPreto;
            transScript.botoes = botoes;
            transScript.digiPet = this;
            transScript.IniciarTransicao(faseAtual, 2);
        }

        faseAtual = 2;
        //StartCoroutine(DigievoluirDepoisDeDelay(faseAtual));
    }

    private IEnumerator RotinaIrParaCenaDigievolucaoBebe()
    {
        if (botoes != null)
        {
            botoes.SetActive(false);
        }

        if (painelPreto != null)
        {
            yield return StartCoroutine(FadeInPainelPreto(duracaoFadeParaCenaNascimento));
        }

        if (modeloAtual != null)
        {
            modeloAtual.SetActive(false);
        }

        if (esperaComTelaPretaAntesDaCenaNascimento > 0f)
        {
            yield return new WaitForSeconds(esperaComTelaPretaAntesDaCenaNascimento);
        }

        CenaDigievolucaoBebeState.ConfigurarTransicao(
            digimonAtual,
            faseAtual,
            2,
            SceneManager.GetActiveScene().name
        );

        SceneManager.LoadScene(nomeCenaDigievolucaoBebe);
    }

    public void AtivarDigimon()
    {
        modeloAtual.SetActive(true);
    }

    public void DesativarDigimon()
    {
        modeloAtual.SetActive(false);
    }

    public void ExecutarAnimacao(string animacao)
    {
        Animator anim = modeloAtual.GetComponent<Animator>();
        if (anim == null)
        {
            anim = modeloAtual.GetComponentInChildren<Animator>(true);
        }

        if (anim != null)
        {
            anim.SetTrigger(animacao);
        }
    }

    private void AplicarFadeDeRetornoSeNecessario()
    {
        if (painelPreto == null)
        {
            return;
        }

        bool deveFadeAoRetornar = CenaDigievolucaoBebeState.ConsumirFadeAoRetornar() || CenaNascimentoState.ConsumirFadeAoRetornar();
        if (!deveFadeAoRetornar)
        {
            return;
        }

        StartCoroutine(FadeOutPainelPreto(
            duracaoFadeAoVoltarDaCenaNascimento,
            esperaComTelaPretaAoVoltarDaCenaNascimento
        ));
    }

    private IEnumerator FadeInPainelPreto(float duracao)
    {
        painelPreto.alpha = 0f;
        painelPreto.gameObject.SetActive(true);

        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            painelPreto.alpha = Mathf.Lerp(0f, 1f, tempo / duracao);
            yield return null;
        }

        painelPreto.alpha = 1f;
    }

    private IEnumerator FadeOutPainelPreto(float duracao, float esperaAntesDeRevelar)
    {
        painelPreto.gameObject.SetActive(true);
        painelPreto.alpha = 1f;

        if (esperaAntesDeRevelar > 0f)
        {
            yield return new WaitForSeconds(esperaAntesDeRevelar);
        }

        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.deltaTime;
            painelPreto.alpha = Mathf.Lerp(1f, 0f, tempo / duracao);
            yield return null;
        }

        painelPreto.alpha = 0f;
        painelPreto.gameObject.SetActive(false);
    }
}
