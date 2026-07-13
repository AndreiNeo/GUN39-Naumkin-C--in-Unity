using UnityEngine;
using UnityEngine.EventSystems;
using System;

public class Unit : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerClickHandler
{
    [SerializeField]
    private MeshRenderer meshRenderer;
    [SerializeField]
    private Material defaultMaterial;
    [SerializeField]
    private Material selectedMaterial;
    [SerializeField]
    private GameObject crown;

    public PlayerTeam Team { get; private set; }
    public UnitType Type { get; private set; }
    public Cell CurrentCell { get; private set; }
    public void SetMaterial(Material material)
    {
        meshRenderer.material = material;
    }
    public static event Action<Unit> OnUnitClicked;

    public void Initialize(PlayerTeam team, UnitType type)
    {
        Team = team;
        Type = type;
    }

    public void SetCell(Cell cell)
    {
        CurrentCell = cell;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Debug.Log($"Hover Unit {Team}");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        OnUnitClicked?.Invoke(this);
    }
    public bool IsSelected { get; private set; }

    public void Select()
    {
        IsSelected = true;
        meshRenderer.material = selectedMaterial;
    }

    public void Deselect()
    {
        IsSelected = false;
        meshRenderer.material = defaultMaterial;
    }
    public void InitializeMaterials(Material normal, Material selected)
    {
        defaultMaterial = normal;
        selectedMaterial = selected;

        meshRenderer.material = defaultMaterial;
    }
    public void Promote()
    {
        Type = UnitType.Queen;
        if (crown != null)
        crown.SetActive(true);
    }
}
