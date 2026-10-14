using UnityEngine;
using UnityEngine.SceneManagement;

public class CenaDigievolucaoBebeControlador : MonoBehaviour
{
    [SerializeField] private TransicaoDigievolucaoBebe transicaoDigievolucaoBebe;
    [SerializeField] private string cenaRetornoPadrao = "Principal";

    private void Awake()
    {
        if (transicaoDigievolucaoBebe == null)
        {
            transicaoDigievolucaoBebe = GetComponentInChildren<TransicaoDigievolucaoBebe>(true);
        }
    }

    private void Start()
    {
        if (transicaoDigievolucaoBebe == null)
        {
            Debug.LogError("CenaDigievolucaoBebeControlador: TransicaoDigievolucaoBebe nao configurada.");
            return;
        }

        if (!CenaDigievolucaoBebeState.PossuiTransicaoPendente)
        {
            Debug.LogWarning("CenaDigievolucaoBebeControlador: nenhuma transicao pendente encontrada. Voltando para a cena padrao.");
            SceneManager.LoadScene(cenaRetornoPadrao);
            return;
        }

        transicaoDigievolucaoBebe.ConfigurarRetornoParaCena(CenaDigievolucaoBebeState.NomeCenaRetorno);
        transicaoDigievolucaoBebe.IniciarTransicao(
            CenaDigievolucaoBebeState.Digievolucoes,
            CenaDigievolucaoBebeState.FaseAtual,
            CenaDigievolucaoBebeState.FaseNova
        );

        CenaDigievolucaoBebeState.LimparTransicaoPendente();
    }
}
