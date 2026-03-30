using UnityEngine.InputSystem;

namespace ResetSystem
{
    internal class ResetKey: ResetSender
    {
        private ResetInputActions _actions;

        private void OnEnable()
        {
            _actions = new ResetInputActions();
            _actions.Enable();
            _actions.Tools.Reset.performed += ResetPressed;
        }

        private void OnDisable()
        {
            _actions.Tools.Reset.performed -= ResetPressed;
            _actions.Disable();
        }

        private void ResetPressed(InputAction.CallbackContext context)
        {
            ButtonPressed();
        }
    }
}
