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
        gameManager.currentGameState = GameManager.GameState.slicing;

        sliceMinigame.SetActive( true );

        gameManager.cuttingboardCamera.SetActive( true );
        gameManager.mainCamera.SetActive( false );
    }
    public void ExitSlicingGame ()
    {
        gameManager.currentGameState = GameManager.GameState.game;

        sliceMinigame.SetActive( false );

        gameManager.mainCamera.SetActive( true );
        gameManager.cuttingboardCamera.SetActive( false );
    }

}