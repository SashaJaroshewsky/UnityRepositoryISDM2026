using System;
using UnityEngine;

namespace BasicsAndSettings
{
    public class ButtonSender : MonoBehaviour
    {
        public event Action OnButtonPressed;

        public void ButtonPressed()
        {
            OnButtonPressed?.Invoke();
        }
    }
}