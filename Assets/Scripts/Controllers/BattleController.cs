using UnityEngine;
using UnityEngine.InputSystem;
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

    /// <summary>
    /// Обрабатывает клавиатуру.
    /// Пока поддерживаются:
    /// ESC - отмена выбора
    /// SPACE - подтверждение действия (реализуем следующим шагом)
    /// </summary>
    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Отмена выбора
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            gameplayCommand.Cancel();
        }

        // Подтверждение
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            gameplayCommand.Confirm();
        }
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
