using UnityEngine;

[CreateAssetMenu(fileName = "BattleSettings", menuName = "Checkers/Battle Settings")]
public class BattleSettings : ScriptableObject
{
    public int BoardSize = 8;
    public float CellSize = 1f;
}
