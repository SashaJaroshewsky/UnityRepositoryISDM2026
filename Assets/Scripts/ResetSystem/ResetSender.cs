using UnityEngine;

namespace ResetSystem
{
    public class ResetSender : MonoBehaviour
    {
        [SerializeField] private ResetSignal _signal;
        public void ButtonPressed()
        {
            _signal.Raise();
        }
    }
}