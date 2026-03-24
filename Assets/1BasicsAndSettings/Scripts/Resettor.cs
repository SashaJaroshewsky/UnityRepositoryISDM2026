using System.Collections.Generic;
using UnityEngine;

namespace BasicsAndSettings
{
    public class Resettor : MonoBehaviour
    {
        [SerializeReference] private List<ResettableObject> _resettableObjects; 
        [SerializeField] private ButtonSender _sender;

        private void Start()
        {
            _sender.OnButtonPressed += ResetAll;
        }

        public void ResetAll()
        {
            foreach (var resettable in _resettableObjects)
            {
                resettable.ResetToInitialState();
            }
        }

        private void OnDestroy()
        {
            _sender.OnButtonPressed -= ResetAll;
        }
    }
}