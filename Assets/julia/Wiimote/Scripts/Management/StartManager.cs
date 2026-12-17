using UnityEngine;
using UnityEngine.InputSystem;

public class StartManager : MonoBehaviour
{
    public void DPadMove ( InputAction.CallbackContext context )
    {
        Vector2 direction = context.ReadValue<Vector2>();
        Debug.Log( "D-pad: " + direction );
    }

    public void Interact ()
    {
        Debug.Log( "Interact pressed!" );
    }
}
