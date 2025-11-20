using UnityEngine;

[CreateAssetMenu(fileName = "Digievolucoes", menuName = "Scriptable Objects/Digievolucoes")]
public class Digievolucoes : ScriptableObject
{
    public string digimon;
    public GameObject[] fases; // 7 elementos, um para cada fase de evolução
}
