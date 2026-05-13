using System;
using System.Collections;

using UnityEngine;

public class Gates : MonoBehaviour
{
    [SerializeField, ReadOnlyAtributte]
    private int _score;

private void OnTriggerEnter(Collider other)
{
    if (IsBall(other.gameObject))
    {
        _score ++;
        Debug.Log("Current score: " + _score);
        Destroy(other.gameObject);
    }
}
private bool IsBall (GameObject obj)
{
    if (obj.GetComponent<Ball>() != null)
    return true;
    return false;
}

}