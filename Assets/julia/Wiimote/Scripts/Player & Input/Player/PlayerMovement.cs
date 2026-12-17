
using UnityEngine;
using UnityEngine.InputSystem;
using WiimoteApi;

[RequireComponent( typeof( Rigidbody ) )]
public class PlayerMovement : MonoBehaviour
{
    public static PlayerMovement Instance { get; private set; }
    public bool InteractTriggered { get; private set; }

    private WiimoteDevice wiimote;
    [SerializeField] private float playerSpeed;
    [SerializeField] private float rotationSpeed;

    private GameManager gameManager;
    private PlayerState playerState;
    private Interactor interactor;
    private BurgerMiniGame burgerMiniGame;
    private Rigidbody rb;
    [SerializeField] private Animator animator;
    private Vector2 movement;
    public bool InteractPressed =>

    wiimote != null && wiimote.a.wasPressedThisFrame;

    private void Update ()
    {
        if ( wiimote == null )
            return;

        if ( wiimote.a.wasPressedThisFrame )
            Interact();

        if ( wiimote.b.wasPressedThisFrame )
            Exit();

    {
        if ( wiimote == null )
            wiimote = InputSystem.GetDevice<WiimoteDevice>();

        if ( wiimote != null && wiimote.a.wasPressedThisFrame )
            Debug.Log( "UNITY RECEIVED WIIMOTE A!" );
    }
}
    private void Awake ()
    {
        //wiimote = InputSystem.GetDevice<WiimoteDevice>(); 
        rb = GetComponent<Rigidbody>();

        gameManager = FindFirstObjectByType<GameManager>();
        interactor = FindFirstObjectByType<Interactor>();

        if ( gameManager == null )
            Debug.LogError( "GameManager not found!" );

        if ( interactor == null )
            Debug.LogError( "Interactor not found!" );

        if ( animator == null )
            Debug.LogWarning( "Animator not found on Player!" );

    }

    public void Interact ()
    {
        Debug.Log( "Interact pressed!" );

        if ( interactor.cuttingboardAccess == true )
        {
            interactor.EnterSlicingGame();
        }
        if ( interactor.grillAccess == true )
        {
            interactor.EnterGrillGame();
        }

        if (gameManager.currentGameState == GameManager.GameState.grill )
        {
            //burgerMiniGame.BurgerFlip( newWidth );
        }
    }
    public void MiniGameInteract ()
    {
        Debug.Log( "MiniGame Interact pressed!" );

        BurgerMiniGame miniGame = FindFirstObjectByType<BurgerMiniGame>();

        if ( miniGame != null )
        {
            miniGame.ButonPres();
        }
    }
    public void Exit ()
    {
        Debug.Log( "Exit pressed!" );
        if ( gameManager.currentGameState != GameManager.GameState.game )
        {
            interactor.ExitMinigame();
        }
    }

    public void Move ( InputAction.CallbackContext context )
    {
        if ( gameManager == null )
            return;

        if ( gameManager.currentGameState == GameManager.GameState.game )
        {
            movement = context.ReadValue<Vector2>();
        }
        else
        {
            movement = Vector2.zero;
        }

        if ( animator != null )
        {
            animator.SetBool( "Walking", movement.sqrMagnitude > 0.01f );
        }
    }
    public void MinigameMove ( InputAction.CallbackContext context )
    {
        if ( gameManager == null )
            return;

        if ( gameManager.currentGameState != GameManager.GameState.slicing )
        {
            Vector2 minigameMovement = context.ReadValue<Vector2>();

            Debug.Log( "Minigame joystick: " + minigameMovement );

        }
    }

    public void AddIngredient ( GameObject ingredient )
    {
        gameManager.burgerIngredients.Add( ingredient );
    }

    // Also, in FixedUpdate, ensure walking is set to false if movement is zero (in case Move is not called):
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

        // Ensure walking is false if not moving
        if ( animator != null )
            animator.SetBool( "Walking", movement.sqrMagnitude > 0.01f );
    }
}
