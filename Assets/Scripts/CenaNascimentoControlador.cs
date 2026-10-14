using UnityEngine;
using UnityEngine.SceneManagement;

public class CenaNascimentoControlador : MonoBehaviour
{
    [SerializeField] private SequenciaNascimento sequenciaNascimento;
    [SerializeField] private string cenaRetornoPadrao = "Principal";

    private void Awake()
    {
        if (sequenciaNascimento == null)
        {
            sequenciaNascimento = GetComponentInChildren<SequenciaNascimento>(true);
        }
    }

    private void Start()
    {
        if (sequenciaNascimento == null)
        {
            Debug.LogError("CenaNascimentoControlador: SequenciaNascimento nao configurada.");
            return;
        }

        if (!CenaNascimentoState.PossuiNascimentoPendente)
        {
            Debug.LogWarning("CenaNascimentoControlador: nenhum nascimento pendente encontrado. Voltando para a cena padrao.");
            SceneManager.LoadScene(cenaRetornoPadrao);
            return;
        }

        sequenciaNascimento.ConfigurarBichinho(CenaNascimentoState.PrefabDoBichinho);
        sequenciaNascimento.ConfigurarMaterialDoOvo(CenaNascimentoState.MaterialDoOvo);
        sequenciaNascimento.ConfigurarRetornoParaCena(CenaNascimentoState.NomeCenaRetorno);
        CenaNascimentoState.LimparNascimentoPendente();
    }
}
