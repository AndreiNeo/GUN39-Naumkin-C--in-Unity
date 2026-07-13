using System;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool IsBusy { get; private set; }

    public void PlayMove(Unit unit, Cell destination, Action onComplete)
    {
        IsBusy = true;

        unit.transform.position = destination.transform.position;

        IsBusy = false;

        onComplete?.Invoke();
    }
}
