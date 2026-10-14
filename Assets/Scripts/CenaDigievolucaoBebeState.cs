using UnityEngine;

public static class CenaDigievolucaoBebeState
{
    public static Digievolucoes Digievolucoes { get; private set; }
    public static int FaseAtual { get; private set; }
    public static int FaseNova { get; private set; }
    public static string NomeCenaRetorno { get; private set; }
    public static bool DeveFadeAoRetornar { get; private set; }
    private static int? faseForcadaAoRetornar;

    public static bool PossuiTransicaoPendente => Digievolucoes != null && !string.IsNullOrWhiteSpace(NomeCenaRetorno);

    public static void ConfigurarTransicao(Digievolucoes digievolucoes, int faseAtual, int faseNova, string nomeCenaRetorno)
    {
        Digievolucoes = digievolucoes;
        FaseAtual = faseAtual;
        FaseNova = faseNova;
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

    public static void LimparTransicaoPendente()
    {
        Digievolucoes = null;
        FaseAtual = 0;
        FaseNova = 0;
        NomeCenaRetorno = null;
    }
}
