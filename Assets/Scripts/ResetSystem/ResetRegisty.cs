using System.Collections.Generic;
using UnityEngine;

namespace ResetSystem
{
    [CreateAssetMenu(menuName = "Game/Reset/ResetRegisty", fileName = "ResetRegisty")]
    public class ResetRegisty: ScriptableObject
    {
        private readonly HashSet<IResettable> _resettables = new();

        public IEnumerable<IResettable> Resettables => _resettables;

        public void Register(IResettable resettable)
        {
            _resettables.Add(resettable);
        }

        public void Unregister(IResettable resettable)
        {
            _resettables.Remove(resettable);
        }
    }
}
