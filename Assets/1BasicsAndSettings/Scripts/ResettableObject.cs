using UnityEngine;

namespace BasicsAndSettings
{
    public class ResettableObject : MonoBehaviour, IResettable
    {
        private Vector3 _initialPosition;
        private Quaternion _initialRotation;
        private Rigidbody _body;
        private void Start()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
            _body = GetComponent<Rigidbody>();
        }
        public void ResetToInitialState()
        {
            transform.position = _initialPosition;
            transform.rotation = _initialRotation;
            _body.angularVelocity = Vector3.zero;
           _body.linearVelocity = Vector3.zero;
        }
    }
}