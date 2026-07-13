using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool InputLocked { get; private set; }

    public void LockInput()
    {
        InputLocked = true;
    }

    public void UnlockInput()
    {
        InputLocked = false;
    }
}
