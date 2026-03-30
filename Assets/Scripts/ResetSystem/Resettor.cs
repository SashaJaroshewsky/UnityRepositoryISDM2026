using UnityEngine;

namespace ResetSystem
{
    public class Resettor : MonoBehaviour
    {
        [SerializeField] private ResetRegisty _resettableObjects;
        [SerializeField] private ResetSignal _senders;

        private void Awake()
        {
            _senders.OnReset += ResetAll;
        }

        public void ResetAll()
        {
            foreach (var resettable in _resettableObjects.Resettables)
            {
                resettable.ResetToInitialState();
            }
        }

        private void OnDestroy()
        {
            _senders.OnReset -= ResetAll;
        }
    }
}