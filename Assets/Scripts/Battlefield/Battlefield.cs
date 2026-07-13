using UnityEngine;
using System.Collections.Generic;

public class Battlefield : MonoBehaviour
{
    [SerializeField] private BattleSettings settings;
    [SerializeField] private Cell cellPrefab;
    [SerializeField] private Material whiteMaterial;
    [SerializeField] private Material blackMaterial;
    [Header("Units")]

[SerializeField]
private Unit unitPrefab;

[SerializeField]
private Material whiteUnitMaterial;

[SerializeField]
private Material blackUnitMaterial;
[SerializeField]
private Material selectedWhiteMaterial;

[SerializeField]
private Material selectedBlackMaterial;

    private Cell[,] cells;

    public Cell[,] Cells => cells;
    private readonly List<Unit> units = new();

    private void Awake()
    {
        GenerateBoard();
        SpawnUnits();
    }

    private void GenerateBoard()
    {
        int size = settings.BoardSize;

        cells = new Cell[size, size];

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Cell cell = Instantiate(
                    cellPrefab,
                    new Vector3(x * settings.CellSize, 0f, y * settings.CellSize),
                    Quaternion.identity,
                    transform);

                cell.Initialize(x, y);
                bool isBlack = (x + y) % 2 == 1;
                cell.SetMaterial(isBlack ? blackMaterial: whiteMaterial);
                cell.name = $"Cell ({x},{y})";

                cells[x, y] = cell;
            }
        }
    }
    private void SpawnUnits()
{
    int size = settings.BoardSize;

    // Черные шашки
    for (int y = 0; y < 3; y++)
    {
        for (int x = 0; x < size; x++)
        {
            if ((x + y) % 2 == 1)
            {
                SpawnUnit(PlayerTeam.Black, x, y);
            }
        }
    }

    // Белые шашки
    for (int y = size - 3; y < size; y++)
    {
        for (int x = 0; x < size; x++)
        {
            if ((x + y) % 2 == 1)
            {
                SpawnUnit(PlayerTeam.White, x, y);
            }
        }
    }
}
private void SpawnUnit(PlayerTeam team, int x, int y)
{
    Cell cell = cells[x, y];

    Unit unit = Instantiate(
        unitPrefab,
        cell.transform.position + Vector3.up * 0.25f,
        Quaternion.identity,
        transform);

    unit.Initialize(team, UnitType.Pawn);

    unit.SetCell(cell);

    cell.SetUnit(unit);
    units.Add(unit);

    if (team == PlayerTeam.White)
{
    unit.InitializeMaterials(
        whiteUnitMaterial,
        selectedWhiteMaterial);
}
else
{
    unit.InitializeMaterials(
        blackUnitMaterial,
        selectedBlackMaterial);
}
}

    public Cell GetCell(int x, int y)
    {
        if (x < 0 || x >= settings.BoardSize) return null;
        if (y < 0 || y >= settings.BoardSize) return null;

        return cells[x, y];
    }
    public List<Unit> GetAllUnits()
{
    return units;
}
public void RemoveUnit(Unit unit)
{
    units.Remove(unit);
}
    
}
