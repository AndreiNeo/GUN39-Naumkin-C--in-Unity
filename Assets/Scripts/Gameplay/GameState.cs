public class GameState
{
    public PlayerTeam CurrentPlayer { get; private set; }

    public Unit SelectedUnit { get; private set; }
    public Unit ForcedUnit { get; private set; }
    public Cell SelectedDestination { get; private set; }

    public GameState()
    {
        CurrentPlayer = PlayerTeam.White;
    }

    public void SelectUnit(Unit unit)
    {
        SelectedUnit = unit;
    }

    public void ClearSelection()
    {
        SelectedUnit = null;
    }

    public void NextTurn()
    {
        CurrentPlayer =
            CurrentPlayer == PlayerTeam.White
                ? PlayerTeam.Black
                : PlayerTeam.White;
    }
    public void SetForcedUnit(Unit unit)
    {
        ForcedUnit = unit;
    }

    public void ClearForcedUnit()
    {
        ForcedUnit = null;
    }
    public void SelectDestination(Cell cell)
    {
        SelectedDestination = cell;
    }

    public void ClearDestination()
    {
        SelectedDestination = null;
    }
}
