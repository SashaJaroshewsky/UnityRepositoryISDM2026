using System;
using UnityEngine;
using UnityEngine.UI;

namespace BasicsAndSettings
{
    public class ResetButton : MonoBehaviour
    {
        [SerializeField] private KeyCode _keyCode;
        [SerializeField] private ButtonSender _button;
        [SerializeField] private Button _buttonUI;

        private void Start()
        {
            _buttonUI?.onClick.AddListener(OnClick);
        }

        private void Update()
        {
            if (Input.GetKeyDown(_keyCode))
            {
                _button.ButtonPressed();
            }
        }

        private void OnClick()
        {
            _button.ButtonPressed();
        }
    }
}