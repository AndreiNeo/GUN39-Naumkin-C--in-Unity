using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class GameplayCommand : IGameplayCommand
{
    private Battlefield battlefield;
    private GameState gameState;
    private MoveService moveService;

    private readonly List<Cell> highlightedCells = new();

    [Inject]
    public void Construct(
        Battlefield battlefield,
        GameState gameState,
        MoveService moveService)
    {
        this.battlefield = battlefield;
        this.gameState = gameState;
        this.moveService = moveService;
    }

    public void Interact(Cell cell)
    {

        if (cell.CurrentUnit == null)
        {
            TryMove(cell);
            return;
        }

        Unit unit = cell.CurrentUnit;
        if (gameState.ForcedUnit != null &&
            unit != gameState.ForcedUnit)
        {
            Debug.Log("Нужно продолжить серию взятий.");

            return;
        }

        if (unit.Team != gameState.CurrentPlayer)
            return;
        bool teamHasCapture = moveService.TeamHasCapture(gameState.CurrentPlayer);

        if (teamHasCapture && !moveService.HasCapture(unit))
        {
            Debug.Log("Нужно выполнить обязательное взятие.");
            return;
        }

        if (gameState.SelectedUnit == unit)
        {
            unit.Deselect();
            gameState.ClearSelection();
            ClearHighlights();
            return;
        }


        if (gameState.SelectedUnit != null)
        {
            gameState.SelectedUnit.Deselect();
            ClearHighlights();
        }

        gameState.SelectUnit(unit);

        unit.Select();

        HighlightMoves(moveService.GetMoves(unit));
    }

    private void HighlightMoves(List<MoveData> moves)
    {
        ClearHighlights();

        foreach (MoveData move in moves)
        {
            move.Destination.Highlight();
            highlightedCells.Add(move.Destination);
        }
    }

    private void ClearHighlights()
    {
        foreach (Cell cell in highlightedCells)
        {
            cell.ResetHighlight();
        }

        highlightedCells.Clear();
    }

    private void TryMove(Cell cell)
    {
        if (gameState.SelectedUnit == null)
            return;

        List<MoveData> moves = moveService.GetMoves(gameState.SelectedUnit);

        MoveData move = moves.Find(x => x.Destination == cell);

        if (move == null)
            return;

        moveService.Move(gameState.SelectedUnit, move.Destination);

        if (move.IsCapture)
        {
            battlefield.RemoveUnit(move.CapturedUnit);

            move.CapturedUnit.CurrentCell.SetUnit(null);

            Object.Destroy(move.CapturedUnit.gameObject);

            List<MoveData> nextMoves =
                moveService.GetMoves(gameState.SelectedUnit);

            bool canContinue =
                nextMoves.Exists(x => x.IsCapture);

            if (canContinue)
            {
                gameState.SetForcedUnit(gameState.SelectedUnit);

                HighlightMoves(nextMoves);

                return;
            }
        }

        gameState.SelectedUnit.Deselect();
        gameState.ClearSelection();
        gameState.ClearForcedUnit();
        ClearHighlights();

        gameState.NextTurn();

        Debug.Log($"Теперь ходит {gameState.CurrentPlayer}");
    }
}
