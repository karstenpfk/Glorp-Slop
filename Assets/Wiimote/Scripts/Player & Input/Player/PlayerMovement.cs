
using UnityEngine;
using UnityEngine.InputSystem;
using WiimoteApi;

[RequireComponent( typeof( Rigidbody ) )]
public class PlayerMovement : MonoBehaviour
{
    private WiimoteDevice wiimote;
    [SerializeField] private float playerSpeed;
    [SerializeField] private float rotationSpeed;

    private GameManager gameManager;
    private Interactor interactor;
    private Rigidbody rb;
    private Vector2 movement;

    private void Update ()
    {
        if ( wiimote == null )
            return;

        if ( wiimote.a.wasPressedThisFrame )
            Interact();

        if ( wiimote.b.wasPressedThisFrame )
            Exit();
    }
    private void Awake ()
    {
        wiimote = InputSystem.GetDevice<WiimoteDevice>();
        rb = GetComponent<Rigidbody>();
        gameManager = FindFirstObjectByType<GameManager>();
        interactor = FindFirstObjectByType<Interactor>();
    }

    public void Interact ()
    {
        Debug.Log( "Interact pressed!" );

        if ( gameManager.cuttingboardInteractUI == true )
        {
            interactor.EnterSlicingGame();
        } 
    }

    public void Exit ()
    {
        Debug.Log( "Exit pressed!" );
        if ( gameManager.currentGameState != GameManager.GameState.game )
        {
            interactor.ExitSlicingGame();
        }
    }

    public void Move ( InputAction.CallbackContext context )
    {
        movement = context.ReadValue<Vector2>();
        //Debug.Log( "Joystick movement: " + movement );
    }

    public void AddIngredient ( GameObject ingredient )
    {
        gameManager.burgerIngredients.Add( ingredient );
    }

    private void FixedUpdate ()
    {
        Vector3 direction = new Vector3( movement.x, 0f, movement.y );

        if ( direction != Vector3.zero )
        {
            Quaternion targetRotation = Quaternion.LookRotation( direction, Vector3.up );
            rb.rotation = Quaternion.Slerp( rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime );
        }

        rb.MovePosition(
            rb.position + direction * playerSpeed * Time.fixedDeltaTime
        );
    }
}
