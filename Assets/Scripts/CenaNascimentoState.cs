using UnityEngine;

public static class CenaNascimentoState
{
    public static GameObject PrefabDoBichinho { get; private set; }
    public static Material MaterialDoOvo { get; private set; }
    public static string NomeCenaRetorno { get; private set; }
    public static bool DeveFadeAoRetornar { get; private set; }
    private static int? faseForcadaAoRetornar;

    public static bool PossuiNascimentoPendente => PrefabDoBichinho != null;

    public static void ConfigurarNascimento(GameObject prefabDoBichinho, Material materialDoOvo, string nomeCenaRetorno)
    {
        PrefabDoBichinho = prefabDoBichinho;
        MaterialDoOvo = materialDoOvo;
        NomeCenaRetorno = nomeCenaRetorno;
    }

    public static void PrepararFadeAoRetornar()
    {
        DeveFadeAoRetornar = true;
    }

    public static void PrepararFaseAoRetornar(int fase)
    {
        faseForcadaAoRetornar = fase;
    }

    public static bool ConsumirFadeAoRetornar()
    {
        bool valorAtual = DeveFadeAoRetornar;
        DeveFadeAoRetornar = false;
        return valorAtual;
    }

    public static int? ConsumirFaseAoRetornar()
    {
        int? valorAtual = faseForcadaAoRetornar;
        faseForcadaAoRetornar = null;
        return valorAtual;
    }

    public static void LimparNascimentoPendente()
    {
        PrefabDoBichinho = null;
        MaterialDoOvo = null;
        NomeCenaRetorno = null;
    }
}
