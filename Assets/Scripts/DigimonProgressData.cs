using System;

[Serializable]
public class DigimonProgressData
{
    public string digimonId;
    public int faseAtual;
    public DigimonStatsData stats = new DigimonStatsData();
    public DigimonLifecycleState lifecycleState = DigimonLifecycleState.Active;
    public string createdAtUtc;
    public string lastUpdatedAtUtc;
}
