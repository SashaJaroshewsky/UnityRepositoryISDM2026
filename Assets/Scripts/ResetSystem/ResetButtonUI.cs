using UnityEngine;
using UnityEngine.UI;

namespace ResetSystem
{
    internal class ResetButtonUI: ResetSender
    {
        [SerializeField] private Button _button;

        private void OnEnable()
        {
            _button.onClick.AddListener(ButtonPressed);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(ButtonPressed);
        }

    }
}
