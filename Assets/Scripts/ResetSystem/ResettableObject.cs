using UnityEngine;

namespace ResetSystem
{
    [RequireComponent(typeof(Rigidbody))]
    public class ResettableObject : MonoBehaviour, IResettable
    {
        [SerializeField] private ResetRegisty _registy;

        private Vector3 _initialPosition;
        private Quaternion _initialRotation;
        private Rigidbody _body;

        private void Start()
        {
            _initialPosition = transform.position;
            _initialRotation = transform.rotation;
            _body = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            _registy.Register(this);
        }
        private void OnDisable()
        {
            _registy.Unregister(this);
        }
        public void ResetToInitialState()
        {
            ResetTransform();
            ResetPhysicalMovement();
        }

        private void ResetTransform()
        {
            transform.SetPositionAndRotation(_initialPosition, _initialRotation);
        }

        private void ResetPhysicalMovement()
        {
            _body.angularVelocity = Vector3.zero;
            _body.linearVelocity = Vector3.zero;
        }
    }
}