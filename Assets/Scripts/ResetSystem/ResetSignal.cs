using System;
using UnityEngine;

namespace ResetSystem
{
    [CreateAssetMenu(menuName = "Game/Reset/ResetSignal",
                     fileName = "ResetSignal")]
    internal class ResetSignal : ScriptableObject
    {
        public event Action OnReset;

        public void Raise()
        {
            OnReset?.Invoke();
        }
    }
}
