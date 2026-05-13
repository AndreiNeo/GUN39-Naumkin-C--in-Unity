using System.Collections;
using UnityEngine;

public class Mover1 : MonoBehaviour
{
    [SerializeField]
    private Vector3 _start = Vector3.zero;

    [SerializeField]
    private Vector3 _end = new Vector3 (5f,0f,0f);

    [SerializeField]
    private float _speed = 2f;

    [SerializeField]
    private float _delay = 1f;

    private Rigidbody _rigidbody;
    private Vector3 _startWorld;
    private Vector3 _endWorld;

    private void Start ()
    {
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.isKinematic = true;
            
            _startWorld = transform.parent != null 
                ? transform.parent.TransformPoint(_start) 
                : _start;
            _endWorld = transform.parent != null 
                ? transform.parent.TransformPoint(_end) 
                : _end;

        StartCoroutine(MoveRoutine());
    }
     private IEnumerator MoveRoutine()
    {
            while (true)
            {
                yield return StartCoroutine(MoveBetweenPoints(_startWorld, _endWorld));
                yield return new WaitForSeconds(_delay);
                yield return StartCoroutine(MoveBetweenPoints(_endWorld, _startWorld));
                yield return new WaitForSeconds(_delay);
            }
    }
 private IEnumerator MoveBetweenPoints(Vector3 from, Vector3 to)
    {
            float distance = Vector3.Distance(from, to);
            float duration = distance / _speed;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.fixedDeltaTime;
                float t = elapsed / duration;
                Vector3 newPosition = Vector3.Lerp(from, to, t);
                _rigidbody.MovePosition(newPosition);
                yield return new WaitForFixedUpdate();
            }
            
            _rigidbody.MovePosition(to);
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Vector3 startWorld, endWorld;
            
            if (transform.parent != null)
            {
                startWorld = transform.parent.TransformPoint(_start);
                endWorld = transform.parent.TransformPoint(_end);
            }
            else
            {
                startWorld = _start;
                endWorld = _end;
            }
            
            // Зелёная точка начала
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(startWorld, 0.3f);
            Gizmos.color = new Color(0, 1, 0, 0.2f);
            Gizmos.DrawSphere(startWorld, 0.3f);
            
            // Красная точка конца
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(endWorld, 0.3f);
            Gizmos.color = new Color(1, 0, 0, 0.2f);
            Gizmos.DrawSphere(endWorld, 0.3f);
            
            // Жёлтая линия пути
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(startWorld, endWorld);
        }

        [ContextMenu("Set Start to Current Position")]
        public void SetStartToCurrentPosition()
        {
            _start = transform.localPosition;
        }
        
        [ContextMenu("Set End to Current Position")]
        public void SetEndToCurrentPosition()
        {
            _end = transform.localPosition;
        }
#endif
        
}