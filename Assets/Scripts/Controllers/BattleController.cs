using UnityEngine;
using Zenject;


public class BattleController : MonoBehaviour
{
    private IGameplayCommand gameplayCommand;

    [Inject]
    public void Construct(IGameplayCommand gameplayCommand)
    {
        this.gameplayCommand = gameplayCommand;
    }

    private void OnEnable()
    {
        Cell.OnCellClicked += OnCellClicked;
        Unit.OnUnitClicked += OnUnitClicked;
    }

    private void OnDisable()
    {
        Cell.OnCellClicked -= OnCellClicked;
        Unit.OnUnitClicked -= OnUnitClicked;
    }

    private void OnCellClicked(Cell cell)
    {
        gameplayCommand.Interact(cell);
    }

    private void OnUnitClicked(Unit unit)
    {
        gameplayCommand.Interact(unit.CurrentCell);
    }
}
