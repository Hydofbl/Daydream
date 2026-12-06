using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Escape or the gamepad's back button presses this panel's back button, so it closes the same way a click does.
public class CloseOnBack : MonoBehaviour
{
    [SerializeField] private Button back;

    private void Update()
    {
        bool pressed = (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
                       || (Gamepad.current != null && Gamepad.current.buttonEast.wasPressedThisFrame);
        if (pressed) back.onClick.Invoke();
    }
}
