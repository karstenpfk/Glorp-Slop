using UnityEngine;

public class Interactor : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;

    [SerializeField] private GameObject sliceMinigame;
    private void OnTriggerEnter ( Collider other )
    {
        if ( other.gameObject.CompareTag( "Grill" ) )
        {
            gameManager.grillInteractUI.SetActive( true );
        }
        if ( other.gameObject.CompareTag( "Cuttingboard" ) )
        {
            gameManager.cuttingboardInteractUI.SetActive( true );
        }
    }
    private void OnTriggerExit ( Collider other )
    {
        gameManager.grillInteractUI.SetActive( false );
        gameManager.cuttingboardInteractUI.SetActive( false );
    }
    public void EnterSlicingGame ()
    {
        if ( gameManager.cuttingboardInteractUI == true )
        {
            gameManager.currentGameState = GameManager.GameState.slicing;

            sliceMinigame.SetActive( true );
        }
    }
    public void ExitSlicingGame ()
    {
        gameManager.currentGameState = GameManager.GameState.game;

        sliceMinigame.SetActive( false );

    }

}