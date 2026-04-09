using UnityEngine;

[CreateAssetMenu(fileName = "DigimonDefinition", menuName = "DigiPet/Digimon Definition")]
public class DigimonDefinition : ScriptableObject
{
    [Header("Identidade")]
    public string id;
    public string displayName;
    public Sprite icon;

    [Header("Dados de Gameplay")]
    public Digievolucoes digievolucoes;
    public VideosDigievolucoes videosDigievolucoes;
    public Material eggMaterial;

    [Header("Preview na selecao")]
    public GameObject previewPrefab;
}
