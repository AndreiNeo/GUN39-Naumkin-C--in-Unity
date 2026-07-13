using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class Cell :
    MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    public int X { get; private set; }
    public int Y { get; private set; }

    [SerializeField]
    private MeshRenderer meshRenderer;
    [SerializeField]
    private GameObject highlight;

    public static event Action<Cell> OnCellClicked;

    public Unit CurrentUnit { get; private set; }
    public void Initialize(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void SetUnit(Unit unit)
    {
        CurrentUnit = unit;
    }

    public void ClearUnit()
    {
        CurrentUnit = null;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"Hover {X}:{Y}");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnCellClicked?.Invoke(this);
    }
    public void Highlight()
    {
        highlight.SetActive(true);
    }

    public void ResetHighlight()
    {
        highlight.SetActive(false);
    }
    public void SetMaterial(Material material)
    {
        meshRenderer.material = material;
    }
}
