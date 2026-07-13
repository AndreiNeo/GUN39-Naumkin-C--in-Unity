using System.Collections.Generic;
using UnityEngine;

public class MoveService
{
    private readonly Battlefield battlefield;

    public MoveService(Battlefield battlefield)
    {
        this.battlefield = battlefield;
    }

    public List<MoveData> GetMoves(Unit unit)
{
    List<MoveData> result = new();

    if (unit.Type == UnitType.Pawn)
        AddPawnMoves(unit, result);

    bool hasCapture = result.Exists(move => move.IsCapture);

    if (hasCapture)
        result.RemoveAll(move => !move.IsCapture);

    return result;
}

    private void AddPawnMoves(Unit unit, List<MoveData> result)
    {
        int direction = unit.Team == PlayerTeam.White ? -1 : 1;

        TryAddMove(unit, -1, direction, result);
        TryAddMove(unit, 1, direction, result);

        TryAddCapture(unit, -1, direction, result);
        TryAddCapture(unit, 1, direction, result);

        TryAddCapture(unit, -1, -direction, result);
        TryAddCapture(unit, 1, -direction, result);
    }

    private void TryAddMove(Unit unit, int dx, int dy, List<MoveData> result)
    {
        Cell cell = battlefield.GetCell(
            unit.CurrentCell.X + dx,
            unit.CurrentCell.Y + dy);

        if (cell == null)
            return;

        if (cell.CurrentUnit != null)
            return;

        result.Add(new MoveData
        {
            Destination = cell
        });
    }

    private void TryAddCapture(Unit unit, int dx, int dy, List<MoveData> result)
    {
        Cell enemy = battlefield.GetCell(
            unit.CurrentCell.X + dx,
            unit.CurrentCell.Y + dy);

        if (enemy == null)
            return;

        if (enemy.CurrentUnit == null)
            return;

        if (enemy.CurrentUnit.Team == unit.Team)
            return;

        Cell landing = battlefield.GetCell(
            unit.CurrentCell.X + dx * 2,
            unit.CurrentCell.Y + dy * 2);

        if (landing == null)
            return;

        if (landing.CurrentUnit != null)
            return;

        result.Add(new MoveData
        {
            Destination = landing,
            CapturedUnit = enemy.CurrentUnit
        });
    }
    public bool HasCapture(Unit unit)
{
    List<MoveData> moves = GetMoves(unit);

    return moves.Exists(move => move.IsCapture);
}
public bool TeamHasCapture(PlayerTeam team)
{
    foreach (Unit unit in battlefield.GetAllUnits())
    {
        if (unit.Team != team)
            continue;

        if (HasCapture(unit))
            return true;
    }

    return false;
}

    public void Move(Unit unit, Cell destination)
    {
        unit.CurrentCell.SetUnit(null);
        destination.SetUnit(unit);
        unit.SetCell(destination);
        unit.transform.position =
            destination.transform.position + Vector3.up * 0.25f;
    }
}
