using System.Collections;
using UnityEngine;
public class Rotator : MonoBehaviour
{
    [SerializeField]
    private Vector3 _rotate = new Vector3(0,90f,0);
    private Rigidbody _rigidbody;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody>();

        StartCoroutine(RotateRoutine());
    }
    private IEnumerator RotateRoutine()
    {
        yield return new WaitForFixedUpdate();
        while(true)
        {
            Vector3 rotationThisFrame = _rotate * Time.fixedDeltaTime;
            _rigidbody.MoveRotation(_rigidbody.rotation * Quaternion.Euler(rotationThisFrame));
            yield return new WaitForFixedUpdate();
        }
    }
}